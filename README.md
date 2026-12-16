# PLC LED Control

A small C# Windows Forms app (.NET 8) that switches an LED on a PLC by sending JSON commands over TCP. It was written during my internship as a first exercise in PC-to-PLC communication. The user interface is in Turkish.

## How it works

- Enter the PLC's IP address and port (default port `5000`), then press the button.
- Each press opens a TCP connection and sends one command:

  ```json
  {"command":"LED","durum":"ON"}
  ```

  or `"durum":"OFF"`. The connection is then closed.
- The status label shows the last state that was sent successfully.
- If the PLC is unreachable or does not answer within 3 seconds, an error is shown and the state is left unchanged.
- The connection runs asynchronously, so the window does not freeze while connecting.

On the PLC side, a TCP server must listen on the chosen port, parse the JSON and set the LED output. That program is not part of this repository.

## Running

Requires Windows and the .NET 8 SDK.

```powershell
dotnet run --project src
```

### Testing without a PLC

`tools/mock_plc.py` is a tiny stand-in server that prints every command it receives:

```powershell
py -3 tools/mock_plc.py 5000
```

Then set the IP in the app to `127.0.0.1`.

## Changes from the first version

- The IP address and port can be set from the window. Before, they were hard-coded.
- The connection is asynchronous with a timeout. Before, a missing PLC froze the window.
- The JSON is built with `System.Text.Json`, and sockets are disposed properly.
- The status label and button text now separate the current state from the next action.
- The unused NModbus package was removed.
- The mock PLC server was added for testing.

## License

MIT
