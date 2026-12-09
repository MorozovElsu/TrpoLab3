"""Start the Release build and check its real HTTP responses (Python 3)."""
import http.cookiejar
import socket
import subprocess
import time
from html.parser import HTMLParser
from pathlib import Path
from urllib.parse import urlencode
from urllib.request import build_opener, HTTPCookieProcessor

class Page(HTMLParser):
    def __init__(self):
        super().__init__()
        self.token = self.volume = ""
        self.in_output = False
        self.text = []

    def handle_starttag(self, tag, attrs):
        values = dict(attrs)
        if values.get("name") == "__RequestVerificationToken":
            self.token = values["value"]
        if tag == "output":
            self.in_output = True

    def handle_endtag(self, tag):
        if tag == "output":
            self.in_output = False

    def handle_data(self, data):
        self.text.append(data)
        if self.in_output:
            self.volume += data

root = Path(__file__).resolve().parents[1]
project = root / "TrpoLab5.WebApp"
dll = project / "bin/Release/net11.0/TrpoLab5.WebApp.dll"
with socket.socket() as sock:
    sock.bind(("127.0.0.1", 0))
    url = f"http://127.0.0.1:{sock.getsockname()[1]}"
client = build_opener(HTTPCookieProcessor(http.cookiejar.CookieJar()))
server = subprocess.Popen(["dotnet", str(dll), "--urls", url], cwd=project)
try:
    for attempt in range(100):
        try:
            with client.open(url, timeout=2) as response:
                page = Page()
                page.feed(response.read().decode())
            break
        except OSError:
            if server.poll() is not None or attempt == 99:
                raise
            time.sleep(.2)
    assert page.token and page.volume == "—"
    for first, second, height, expected, error in [
        ("5","2","8","326,7256",""), ("9","4","6","835,6636",""),
        ("2,5","1","2","20,4204",""), ("2.5","1","2","20,4204",""),
        ("0","1","2","—","положительное"), ("abc","1","2","—","положительное"),
        ("5","2","","—","Введите размер.")]:
        body = urlencode(dict(First=first, Second=second, Height=height,
                              __RequestVerificationToken=page.token)).encode()
        with client.open(url, body, timeout=5) as response:
            page = Page()
            page.feed(response.read().decode())
        assert page.volume == expected and error in "".join(page.text), (first,second,height,page.volume)
        print(f"PASS {first!r}, {second!r}, {height!r}")
finally:
    server.terminate()
    server.wait(timeout=10)
