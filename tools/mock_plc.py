"""Minimal stand-in for the PLC: prints every JSON command it receives.

Usage: python mock_plc.py [port]   (default port 5000)
Then set the app's IP to 127.0.0.1.
"""
import json
import socket
import sys

port = int(sys.argv[1]) if len(sys.argv) > 1 else 5000

with socket.create_server(("127.0.0.1", port)) as server:
    print(f"Mock PLC listening on 127.0.0.1:{port}", flush=True)
    while True:
        conn, addr = server.accept()
        with conn:
            data = b""
            while chunk := conn.recv(1024):
                data += chunk
        text = data.decode("utf-8")
        try:
            msg = json.loads(text)
            state = msg.get("durum")
            print(f"command={msg.get('command')} durum={state} raw={text}", flush=True)
        except json.JSONDecodeError:
            print(f"invalid JSON: {text!r}", flush=True)
