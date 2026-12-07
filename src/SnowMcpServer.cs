using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace AntigravitySnowMcp
{
    internal sealed class SnowState
    {
        public bool Enabled = false;
        public string Density = "medium";
        public bool TopFrost = true;
        public bool CursorBreeze = true;
        public bool OnlyWhenFocused = false;
    }

    internal static class Program
    {
        private const string LegacyV1MutexName = "Local\\AntigravityWindowSnowOverlay_v1_Mutex";
        private const string LegacyV1QuitEventName = "Local\\AntigravityWindowSnowOverlay_v1_Quit";
        private const string V2MutexName = "Local\\AntigravityWindowSnowOverlay_v2_Mutex";
        private const string V2QuitEventName = "Local\\AntigravityWindowSnowOverlay_v2_Quit";
        private const string V2ReloadEventName = "Local\\AntigravityWindowSnowOverlay_v2_Reload";

        private const string AppUri = "ui://snow/app.html";
        private const string AppMime = "text/html;profile=mcp-app";

        private static string _overlayExePath;
        private static string _stateFilePath;
        private static string _htmlFilePath;
        private static readonly JavaScriptSerializer _json = new JavaScriptSerializer { MaxJsonLength = 16 * 1024 * 1024 };

        private static void Main(string[] args)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _overlayExePath = Path.Combine(baseDir, "AntigravitySnow.exe");
            _stateFilePath = Path.Combine(baseDir, "state.json");
            _htmlFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".gemini", "config", "plugins", "snow-overlay", "ui", "app.html");

            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (args[i] == "--overlay" && i + 1 < args.Length)
                        _overlayExePath = args[++i];
                    else if (args[i] == "--state" && i + 1 < args.Length)
                        _stateFilePath = args[++i];
                    else if (args[i] == "--html" && i + 1 < args.Length)
                        _htmlFilePath = args[++i];
                }
            }

            Console.InputEncoding = new UTF8Encoding(false);
            Console.OutputEncoding = new UTF8Encoding(false);

            using (Stream stdin = Console.OpenStandardInput())
            using (Stream stdout = Console.OpenStandardOutput())
            using (StreamReader reader = new StreamReader(stdin, new UTF8Encoding(false)))
            using (StreamWriter writer = new StreamWriter(stdout, new UTF8Encoding(false)))
            {
                writer.NewLine = "\n";
                writer.AutoFlush = true;

                while (true)
                {
                    string line = ReadNextJsonMessage(reader);
                    if (line == null)
                        break;

                    line = line.Trim();
                    if (line.Length == 0)
                        continue;

                    string response = HandleJsonRpc(line);
                    if (!string.IsNullOrEmpty(response))
                    {
                        writer.WriteLine(response);
                    }
                }
            }
        }

        private static string ReadNextJsonMessage(StreamReader reader)
        {
            string line = reader.ReadLine();
            if (line == null) return null;

            // Support optional Content-Length framing just in case, while defaulting to standard MCP newline-delimited JSON
            if (line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
            {
                int len = 0;
                int.TryParse(line.Substring("Content-Length:".Length).Trim(), out len);
                string headerLine;
                while ((headerLine = reader.ReadLine()) != null && headerLine.Length > 0) { }
                if (len <= 0) return string.Empty;
                char[] buf = new char[len];
                int readTotal = 0;
                while (readTotal < len)
                {
                    int n = reader.Read(buf, readTotal, len - readTotal);
                    if (n <= 0) break;
                    readTotal += n;
                }
                return new string(buf, 0, readTotal);
            }

            return line;
        }

        private static string HandleJsonRpc(string raw)
        {
            Dictionary<string, object> req;
            try
            {
                req = _json.Deserialize<Dictionary<string, object>>(raw);
            }
            catch
            {
                return null;
            }

            if (req == null) return null;

            bool hasId = req.ContainsKey("id");
            object id = hasId ? req["id"] : null;
            string method = req.ContainsKey("method") && req["method"] != null ? req["method"].ToString() : string.Empty;
            Dictionary<string, object> @params = req.ContainsKey("params") ? req["params"] as Dictionary<string, object> : null;

            // Notifications (no id) produce no response
            if (!hasId)
                return null;

            try
            {
                object result;
                if (method == "initialize")
                {
                    result = HandleInitialize(@params);
                }
                else if (method == "ping")
                {
                    result = new Dictionary<string, object>();
                }
                else if (method == "tools/list")
                {
                    result = HandleToolsList();
                }
                else if (method == "tools/call")
                {
                    result = HandleToolsCall(@params);
                }
                else if (method == "resources/list")
                {
                    result = HandleResourcesList();
                }
                else if (method == "resources/templates/list")
                {
                    result = new Dictionary<string, object> { { "resourceTemplates", new object[0] } };
                }
                else if (method == "resources/read")
                {
                    result = HandleResourcesRead(@params);
                }
                else
                {
                    return SerializeError(id, -32601, "Method not found: " + method);
                }

                Dictionary<string, object> resp = new Dictionary<string, object>();
                resp["jsonrpc"] = "2.0";
                resp["id"] = id;
                resp["result"] = result;
                return _json.Serialize(resp);
            }
            catch (Exception ex)
            {
                return SerializeError(id, -32603, ex.Message);
            }
        }

        private static string SerializeError(object id, int code, string message)
        {
            Dictionary<string, object> resp = new Dictionary<string, object>();
            resp["jsonrpc"] = "2.0";
            resp["id"] = id;
            resp["error"] = new Dictionary<string, object>
            {
                { "code", code },
                { "message", message }
            };
            return _json.Serialize(resp);
        }

        private static object HandleInitialize(Dictionary<string, object> @params)
        {
            string clientProto = "2025-03-26";
            if (@params != null && @params.ContainsKey("protocolVersion") && @params["protocolVersion"] != null)
            {
                string p = @params["protocolVersion"].ToString();
                if (p.StartsWith("202", StringComparison.Ordinal))
                    clientProto = p;
            }

            return new Dictionary<string, object>
            {
                { "protocolVersion", clientProto },
                {
                    "capabilities", new Dictionary<string, object>
                    {
                        { "tools", new Dictionary<string, object> { { "listChanged", false } } },
                        { "resources", new Dictionary<string, object> { { "listChanged", false }, { "subscribe", false } } }
                    }
                },
                {
                    "serverInfo", new Dictionary<string, object>
                    {
                        { "name", "snow-overlay" },
                        { "version", "1.0.0" }
                    }
                }
            };
        }

        private static object HandleResourcesList()
        {
            Dictionary<string, object> res = new Dictionary<string, object>
            {
                { "uri", AppUri },
                { "name", "Antigravity 窗口飘雪控制面板" },
                { "description", "交互式雪花样式开关按钮与飘雪特效设置面板" },
                { "mimeType", AppMime },
                {
                    "_meta", new Dictionary<string, object>
                    {
                        { "ui", new Dictionary<string, object> { { "prefersBorder", false } } }
                    }
                }
            };
            return new Dictionary<string, object>
            {
                { "resources", new object[] { res } }
            };
        }

        private static object HandleResourcesRead(Dictionary<string, object> @params)
        {
            string uri = (@params != null && @params.ContainsKey("uri") && @params["uri"] != null)
                ? @params["uri"].ToString()
                : string.Empty;

            if (!string.Equals(uri, AppUri, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Unknown resource URI: " + uri);

            string html = File.Exists(_htmlFilePath)
                ? File.ReadAllText(_htmlFilePath, Encoding.UTF8)
                : "<!DOCTYPE html><html><body>Snow UI HTML not found.</body></html>";

            Dictionary<string, object> item = new Dictionary<string, object>
            {
                { "uri", AppUri },
                { "mimeType", AppMime },
                { "text", html },
                {
                    "_meta", new Dictionary<string, object>
                    {
                        { "ui", new Dictionary<string, object> { { "prefersBorder", false } } }
                    }
                }
            };

            return new Dictionary<string, object>
            {
                { "contents", new object[] { item } }
            };
        }

        private static object HandleToolsList()
        {
            Dictionary<string, object> panelTool = new Dictionary<string, object>
            {
                { "name", "snow_panel" },
                { "title", "❄️ 窗口飘雪" },
                { "description", "在侧边栏或辅助面板打开 Antigravity 窗口飘雪控制面板（带雪花样式开关按钮）。" },
                {
                    "inputSchema", new Dictionary<string, object>
                    {
                        { "type", "object" },
                        {
                            "properties", new Dictionary<string, object>
                            {
                                {
                                    "action", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "enum", new string[] { "status", "toggle", "on", "off" } },
                                        { "description", "可选操作：打开面板时保持当前状态(status)或直接开启/关闭/切换。" }
                                    }
                                }
                            }
                        }
                    }
                },
                {
                    "_meta", new Dictionary<string, object>
                    {
                        {
                            "ui", new Dictionary<string, object>
                            {
                                { "resourceUri", AppUri },
                                { "visibility", new string[] { "model", "app" } }
                            }
                        },
                        {
                            "com.google.antigravity/ui", new Dictionary<string, object>
                            {
                                {
                                    "entrypoints", new object[]
                                    {
                                        new Dictionary<string, object> { { "type", "aux_pane" }, { "title", "❄️ 窗口飘雪" } },
                                        new Dictionary<string, object> { { "type", "global" }, { "title", "❄️ 窗口飘雪" } }
                                    }
                                }
                            }
                        }
                    }
                }
            };

            Dictionary<string, object> inlineTool = new Dictionary<string, object>
            {
                { "name", "snow_inline_button" },
                { "title", "❄️ 窗口飘雪开关" },
                { "description", "在当前聊天对话中直接显示交互式雪花开关按钮，让用户一键开启或关闭窗口飘雪特效并调节雪量。" },
                {
                    "inputSchema", new Dictionary<string, object>
                    {
                        { "type", "object" },
                        { "properties", new Dictionary<string, object>() }
                    }
                },
                {
                    "_meta", new Dictionary<string, object>
                    {
                        {
                            "ui", new Dictionary<string, object>
                            {
                                { "resourceUri", AppUri },
                                { "visibility", new string[] { "model", "app" } }
                            }
                        }
                    }
                }
            };

            Dictionary<string, object> actionTool = new Dictionary<string, object>
            {
                { "name", "snow_action" },
                { "title", "切换飘雪特效设置" },
                { "description", "实时开启、关闭、切换 Antigravity 窗口飘雪特效，或修改雪量、冰霜、鼠标微风设置。" },
                {
                    "inputSchema", new Dictionary<string, object>
                    {
                        { "type", "object" },
                        {
                            "properties", new Dictionary<string, object>
                            {
                                {
                                    "action", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "enum", new string[] { "status", "toggle", "on", "off", "set", "quit" } }
                                    }
                                },
                                {
                                    "density", new Dictionary<string, object>
                                    {
                                        { "type", "string" },
                                        { "enum", new string[] { "light", "medium", "heavy" } }
                                    }
                                },
                                { "topFrost", new Dictionary<string, object> { { "type", "boolean" } } },
                                { "cursorBreeze", new Dictionary<string, object> { { "type", "boolean" } } },
                                { "onlyWhenFocused", new Dictionary<string, object> { { "type", "boolean" } } }
                            }
                        }
                    }
                },
                {
                    "_meta", new Dictionary<string, object>
                    {
                        {
                            "ui", new Dictionary<string, object>
                            {
                                { "visibility", new string[] { "model", "app" } }
                            }
                        }
                    }
                }
            };

            return new Dictionary<string, object>
            {
                { "tools", new object[] { panelTool, inlineTool, actionTool } }
            };
        }

        private static object HandleToolsCall(Dictionary<string, object> @params)
        {
            string name = (@params != null && @params.ContainsKey("name") && @params["name"] != null)
                ? @params["name"].ToString()
                : string.Empty;

            Dictionary<string, object> args = (@params != null && @params.ContainsKey("arguments"))
                ? @params["arguments"] as Dictionary<string, object>
                : null;

            if (name != "snow_panel" && name != "snow_inline_button" && name != "snow_action")
                throw new InvalidOperationException("Unknown tool: " + name);

            return ExecuteSnowCommand(args);
        }

        private static object ExecuteSnowCommand(Dictionary<string, object> args)
        {
            string action = "status";
            if (args != null && args.ContainsKey("action") && args["action"] != null)
                action = args["action"].ToString().ToLowerInvariant();

            SnowState state = LoadState();
            bool v2Running = IsMutexAlive(V2MutexName);
            bool v1Running = IsMutexAlive(LegacyV1MutexName);
            bool currentlySnowing = (v2Running && state.Enabled) || v1Running;

            // Apply optional property updates first
            bool mutated = false;
            if (args != null)
            {
                if (args.ContainsKey("density") && args["density"] != null)
                {
                    string d = args["density"].ToString().ToLowerInvariant();
                    if (d == "light" || d == "medium" || d == "heavy")
                    {
                        state.Density = d;
                        mutated = true;
                    }
                }
                if (args.ContainsKey("topFrost") && args["topFrost"] != null)
                {
                    state.TopFrost = Convert.ToBoolean(args["topFrost"]);
                    mutated = true;
                }
                if (args.ContainsKey("cursorBreeze") && args["cursorBreeze"] != null)
                {
                    state.CursorBreeze = Convert.ToBoolean(args["cursorBreeze"]);
                    mutated = true;
                }
                if (args.ContainsKey("onlyWhenFocused") && args["onlyWhenFocused"] != null)
                {
                    state.OnlyWhenFocused = Convert.ToBoolean(args["onlyWhenFocused"]);
                    mutated = true;
                }
            }

            if (action == "quit")
            {
                state.Enabled = false;
                SaveState(state);
                SignalEvent(LegacyV1QuitEventName);
                SignalEvent(V2QuitEventName);
                Thread.Sleep(60);
                currentlySnowing = false;
                v2Running = false;
            }
            else if (action == "toggle" || action == "on" || action == "off")
            {
                bool targetOn = (action == "on") ? true : (action == "off") ? false : !currentlySnowing;
                state.Enabled = targetOn;
                SaveState(state);

                if (v1Running)
                {
                    SignalEvent(LegacyV1QuitEventName);
                    Thread.Sleep(80);
                }

                if (targetOn)
                {
                    if (!v2Running)
                    {
                        v2Running = StartOverlayProcess();
                    }
                    else
                    {
                        SignalEvent(V2ReloadEventName);
                    }
                    currentlySnowing = v2Running;
                }
                else
                {
                    if (v2Running)
                    {
                        SignalEvent(V2ReloadEventName);
                    }
                    currentlySnowing = false;
                }
            }
            else if (action == "set" || mutated)
            {
                // Keep current enabled status unless not running
                state.Enabled = currentlySnowing;
                SaveState(state);
                if (v2Running)
                {
                    SignalEvent(V2ReloadEventName);
                }
            }

            string summaryText = currentlySnowing
                ? string.Format("❄️ 窗口飘雪已开启（雪量：{0}，顶部冰霜：{1}，鼠标微风：{2}）",
                    state.Density, state.TopFrost ? "开" : "关", state.CursorBreeze ? "开" : "关")
                : "窗口飘雪当前处于关闭状态。点击雪花按钮即可开启。";

            Dictionary<string, object> structured = new Dictionary<string, object>
            {
                { "enabled", currentlySnowing },
                { "running", v2Running },
                { "density", state.Density },
                { "topFrost", state.TopFrost },
                { "cursorBreeze", state.CursorBreeze },
                { "onlyWhenFocused", state.OnlyWhenFocused }
            };

            return new Dictionary<string, object>
            {
                {
                    "content", new object[]
                    {
                        new Dictionary<string, object>
                        {
                            { "type", "text" },
                            { "text", summaryText }
                        }
                    }
                },
                { "structuredContent", structured }
            };
        }

        private static bool StartOverlayProcess()
        {
            if (!File.Exists(_overlayExePath))
                return false;

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = _overlayExePath;
                psi.Arguments = string.Format("--silent --state \"{0}\"", _stateFilePath);
                psi.WorkingDirectory = Path.GetDirectoryName(_overlayExePath);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                Process p = Process.Start(psi);
                if (p == null) return false;

                // Wait briefly up to 400ms for overlay mutex to come online
                for (int i = 0; i < 16; i++)
                {
                    if (IsMutexAlive(V2MutexName))
                        return true;
                    Thread.Sleep(25);
                }
                return !p.HasExited;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsMutexAlive(string name)
        {
            try
            {
                using (Mutex m = Mutex.OpenExisting(name))
                {
                    return m != null;
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool SignalEvent(string name)
        {
            try
            {
                using (EventWaitHandle e = EventWaitHandle.OpenExisting(name))
                {
                    e.Set();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private static SnowState LoadState()
        {
            SnowState s = new SnowState();
            try
            {
                if (!File.Exists(_stateFilePath))
                    return s;
                string raw = File.ReadAllText(_stateFilePath, Encoding.UTF8);
                Dictionary<string, object> d = _json.Deserialize<Dictionary<string, object>>(raw);
                if (d == null) return s;

                if (d.ContainsKey("enabled") && d["enabled"] != null)
                    s.Enabled = Convert.ToBoolean(d["enabled"]);
                if (d.ContainsKey("density") && d["density"] != null)
                    s.Density = d["density"].ToString().ToLowerInvariant();
                if (d.ContainsKey("topFrost") && d["topFrost"] != null)
                    s.TopFrost = Convert.ToBoolean(d["topFrost"]);
                if (d.ContainsKey("cursorBreeze") && d["cursorBreeze"] != null)
                    s.CursorBreeze = Convert.ToBoolean(d["cursorBreeze"]);
                if (d.ContainsKey("onlyWhenFocused") && d["onlyWhenFocused"] != null)
                    s.OnlyWhenFocused = Convert.ToBoolean(d["onlyWhenFocused"]);
            }
            catch { }
            return s;
        }

        private static void SaveState(SnowState s)
        {
            try
            {
                string dir = Path.GetDirectoryName(_stateFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string json = string.Format(
                    "{{\n  \"enabled\": {0},\n  \"density\": \"{1}\",\n  \"topFrost\": {2},\n  \"cursorBreeze\": {3},\n  \"onlyWhenFocused\": {4}\n}}\n",
                    s.Enabled ? "true" : "false",
                    s.Density,
                    s.TopFrost ? "true" : "false",
                    s.CursorBreeze ? "true" : "false",
                    s.OnlyWhenFocused ? "true" : "false");

                string tmp = _stateFilePath + ".tmp";
                File.WriteAllText(tmp, json, Encoding.UTF8);
                if (File.Exists(_stateFilePath)) File.Delete(_stateFilePath);
                File.Move(tmp, _stateFilePath);
            }
            catch { }
        }
    }
}
