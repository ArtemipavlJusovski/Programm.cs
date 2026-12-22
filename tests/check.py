import json, os, pathlib, subprocess, tempfile, time, urllib.parse, urllib.request, urllib.error
root = pathlib.Path(__file__).resolve().parents[1]
port = 3300
base = f"http://127.0.0.1:{port}/spare-parts"
def get(**params):
    url = base + ("?" + urllib.parse.urlencode(params) if params else "")
    with urllib.request.urlopen(url, timeout=15) as response:
        assert response.status == 200
        assert response.headers.get_content_type() == "application/json"
        return json.load(response)
def check(path, real=False):
    env = os.environ | {"SPARE_PARTS_FILE": str(path), "ASPNETCORE_URLS": f"http://127.0.0.1:{port}"}
    proc = subprocess.Popen(["dotnet", str(root / "bin/Debug/net8.0/SparePartsApi.dll")], env=env)
    try:
        for i in range(120):
            if proc.poll() is not None: raise RuntimeError(f"server exited {proc.returncode}")
            try: first = get(); break
            except (OSError, urllib.error.URLError): time.sleep(1)
        else: raise RuntimeError("API did not start")
        second = get(page=2)
        assert len(first)==30 and len(second)>0
        assert first != second
        print("PASS: HTTP JSON and pagination")
        sn = first[0]["sn"]
        matches = get(sn=sn)
        assert any(p["sn"] == sn for p in matches) and all(sn.lower() in p["sn"].lower() for p in matches)
        name = first[0]["name"]
        assert name
        matches = get(name=name)
        assert matches and all(name.lower() in p["name"].lower() for p in matches)
        print("PASS: serial and name filters")
        for sort, reverse in [("price",False),("-price",True)]:
            a = get(sort=sort) + get(sort=sort,page=2)
            price = [p["price"] for p in a]
            assert price == sorted(price,reverse=reverse)
        print("PASS: sorting before pagination")
        for params in [{"page":0},{"sort":"bad"}]:
            try: get(**params); raise AssertionError("expected HTTP 400")
            except urllib.error.HTTPError as ex: assert ex.code == 400
        assert not get(sn="NONEXISTENT_TEST_987654321")
        print("PASS: validation and empty result")
        if not real:
            assert first[0] == {"sn":"000000","name":"Õli; filter 0","price":49.5}
            assert len(second) == 15
            assert len(get(name="filter",page=2)) == 15
            print("PASS: headerless data, leading zero, quote, decimal comma and Baltic characters")
    finally:
        proc.terminate()
        try: proc.wait(timeout=10)
        except subprocess.TimeoutExpired: proc.kill(); proc.wait()
if __name__ == "__main__":
    import sys
    if len(sys.argv)>1:
        check(pathlib.Path(sys.argv[1]).resolve(), real=True)
    else:
        with tempfile.TemporaryDirectory() as tmp:
            f = pathlib.Path(tmp)/"LE.txt"
            rows=[]
            for i in range(45):
                row=[f"{i:06}",f"Õli; filter {i}","0","0","0","0","0","","0","KIA",f"{49-i},5"]
                rows.append("\t".join('"'+x+'"' for x in row))
            f.write_bytes(("\n".join(rows)+"\n").encode("cp1257"))
            check(f)
