"""Small standard MCP Streamable HTTP client. Reads auth locally; never prints it."""
import json
import pathlib
import tomllib
import urllib.request


class PixelLabMcp:
    def __init__(self):
        config = tomllib.loads((pathlib.Path.home() / ".codex/config.toml").read_text(encoding="utf-8-sig"))["mcp_servers"]["pixellab"]
        self.url = config["url"]
        if self.url != "https://api.pixellab.ai/mcp":
            raise ValueError("Unexpected MCP endpoint")
        self.headers = {**config["http_headers"], "Content-Type": "application/json", "Accept": "application/json, text/event-stream"}
        self.counter = 0
        init = self.rpc("initialize", {"protocolVersion": "2025-03-26", "capabilities": {}, "clientInfo": {"name": "aurora-authoring", "version": "1.0"}})
        self.headers["MCP-Protocol-Version"] = init.get("protocolVersion", "2025-03-26")
        self.rpc("notifications/initialized", notification=True)

    def rpc(self, method, params=None, notification=False):
        self.counter += 1
        payload = {"jsonrpc": "2.0", "method": method}
        if not notification:
            payload["id"] = self.counter
        if params is not None:
            payload["params"] = params
        request = urllib.request.Request(self.url, data=json.dumps(payload).encode(), headers=self.headers, method="POST")
        with urllib.request.urlopen(request, timeout=90) as response:
            if response.headers.get("Mcp-Session-Id"):
                self.headers["Mcp-Session-Id"] = response.headers["Mcp-Session-Id"]
            text = response.read().decode()
        if not text.strip():
            return {}
        try:
            data = json.loads(text)
        except json.JSONDecodeError:
            messages = [json.loads(line[5:].strip()) for line in text.splitlines() if line.startswith("data:")]
            data = next(m for m in reversed(messages) if "result" in m or "error" in m)
        if "error" in data:
            raise RuntimeError("MCP error: " + str(data["error"]))
        return data.get("result", {})

    def tools(self):
        return self.rpc("tools/list", {})["tools"]

    def call(self, name, arguments):
        return self.rpc("tools/call", {"name": name, "arguments": arguments})
