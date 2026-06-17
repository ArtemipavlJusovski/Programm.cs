# Harjutus 2 - Auto varuosade HTTP API

## Projekti kirjeldus

See projekt loeb CSV failist auto varuosade andmed ja pakub neid HTTP API kaudu JSON formaadis.

Andmed laaditakse mällu programmi käivitamisel, et vältida faili korduvat lugemist ja parandada jõudlust.

## Funktsionaalsus

Rakendus toetab:

- Varuosade loetelu kuvamine
- Otsing nime järgi (?name=)
- Otsing seerianumbri järgi (?sn=)
- Sorteerimine (?sort=price või ?sort=-price)
- Lehekülgede kaupa kuvamine (?page=)
  - 30 tulemust lehel

## Näited

- /spare-parts
- /spare-parts?page=2
- /spare-parts?name=polt
- /spare-parts?sn=12345
- /spare-parts?sort=price
- /spare-parts?sort=-price

## Tehnoloogiad

- C#
- ASP.NET Core Minimal API
- CSV failitöötlus
- LINQ
- JSON vastused

## Tööpõhimõte

1. CSV fail loetakse käivitamisel mällu
2. Andmed salvestatakse List struktuuri
3. HTTP päringute korral rakendatakse filter, sort ja pagination
4. Tulemused tagastatakse JSON formaadis
