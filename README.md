# Harjutus 2 – Auto varuosade HTTP API
Artemi Pavljukovski, K-TA-23B.

[Ülesande tingimused](https://github.com/timotr/harjutused/blob/main/hajusrakendused/spareparts.md) • [Õpetaja lähtefail LE.txt](https://github.com/timotr/harjutused/blob/main/hajusrakendused/LE.txt)

## Käivitamine (.NET 8)
```bash
curl -L --fail 'https://raw.githubusercontent.com/timotr/harjutused/main/hajusrakendused/LE.txt' -o LE.txt
dotnet build
dotnet run --no-build --urls http://localhost:3300
```
LE.txt loetakse üks kord mällu käivitamisel. Originaalfaili esimesed read on päiseta, jutumärkides ja tabulaatoriga eraldatud; komaga kümnendmurrud. Koodi ja nime jaoks kasutatakse esimest ja teist veergu. Hinna jaoks on valitud 11. veerg (näiteks esimese rea 109), sest see näib olevat lõpphind; veeru tähendus ja Windows-1257 kodeering vajavad õpetaja kinnitust. Vigased read loendatakse ja kuvatakse logis, mitte ei muudeta hindu nulliks. Andmefaili ennast ei kopeerita GitHubi.

## Näited
- http://localhost:3300/spare-parts
- http://localhost:3300/spare-parts?page=2
- http://localhost:3300/spare-parts?name=polt
- http://localhost:3300/spare-parts?sn=00002356517
- http://localhost:3300/spare-parts?sort=price
- http://localhost:3300/spare-parts?sort=-price&page=2

API tagastab JSON-i, filtreerib nime ja koodi järgi (ka koos), sorteerib enne lehekülgede moodustamist, 30 kirjet lehel, vigaste parameetrite korral HTTP 400.

## Kontrollimine
```bash
python3 tests/check.py
python3 tests/check.py LE.txt
```
Esimene test kasutab 45 sünteetilist rida, sh juhtnullid, koma, tabulaator ja eesti tähed. Teine test kasutab päris LE.txt faili. CI teeb mõlemad kontrollid. Testandmed ei asenda õpetaja originaalfaili.
