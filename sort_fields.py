import os
import re

HEDEF_KLASOR = "./Supercell.Magic.Logic"

TIP_ONCELIGI = {
    "bool": 1, "Boolean": 1, "System.Boolean": 1,
    "int": 2, "Int32": 2, "System.Int32": 2,
    "string": 3, "String": 3, "System.String": 3,
    "bool[]": 4, "Boolean[]": 4, "System.Boolean[]": 4,
    "int[]": 5, "Int32[]": 5, "System.Int32[]": 5,
    "string[]": 6, "String[]": 6, "System.String[]": 6,
}

# Hedeflenen private/readonly ilkel instance field'ları doğrular (dizi ve çoklu tanımlamalar dahil)
FIELD_DOGRULA_RE = re.compile(
    r'^\s*'
    r'(?P<mods>(?:(?:private|readonly|volatile|new)\s+)*)'
    r'(?P<type>(?:bool|Boolean|System\.Boolean|int|Int32|System\.Int32|string|String|System\.String)(?:\s*\[\s*\])?)'
    r'(?=\s|;|\n|\r)'
    r'\s*(?P<names>[A-Za-z_]\w*(?:\s*=\s*[^;=>\(]+?)?(?:\s*,\s*[A-Za-z_]\w*(?:\s*=\s*[^;=>\(]+?)?)*)'
    r'\s*;\s*$',
    re.DOTALL
)

def yorumlari_temizle(kod: str) -> str:
    def bosluk_yap(m):
        return re.sub(r'[^\n]', ' ', m.group(0))
    return re.sub(r'//[^\n]*|/\*[\s\S]*?\*/', bosluk_yap, kod)

def ifadeleri_bul_ve_derinlik_hesapla(govde: str):
    n = len(govde)
    i = 0
    derinlik = 0
    ifade_baslangic = 0
    ifadeler = []

    while i < n:
        ch = govde[i]

        if ch == '/' and i + 1 < n and govde[i + 1] == '/':
            son = govde.find('\n', i)
            i = n if son == -1 else son + 1
            continue

        if ch == '/' and i + 1 < n and govde[i + 1] == '*':
            son = govde.find('*/', i + 2)
            i = n if son == -1 else son + 2
            continue

        if ch == '@' and i + 1 < n and govde[i + 1] == '"':
            i += 2
            while i < n:
                if govde[i] == '"':
                    if i + 1 < n and govde[i + 1] == '"':
                        i += 2
                        continue
                    i += 1
                    break
                i += 1
            continue

        if ch == '"':
            i += 1
            while i < n:
                if govde[i] == '\\':
                    i += 2
                    continue
                if govde[i] == '"':
                    i += 1
                    break
                i += 1
            continue

        if ch == "'":
            i += 1
            while i < n:
                if govde[i] == '\\':
                    i += 2
                    continue
                if govde[i] == "'":
                    i += 1
                    break
                i += 1
            continue

        if ch == '{':
            derinlik += 1
            i += 1
            continue

        if ch == '}':
            derinlik -= 1
            if derinlik == 0:
                ifade_baslangic = i + 1
            i += 1
            continue

        if ch == ';' and derinlik == 0:
            bitis = i + 1
            satir_sonu = govde.find('\n', bitis)
            if satir_sonu != -1:
                kalan_satir = govde[bitis:satir_sonu]
                if re.match(r'^[ \t]*(?://[^\n]*)?\r?$', kalan_satir):
                    bitis = satir_sonu + 1

            ham_blok = govde[ifade_baslangic:bitis]
            ifadeler.append((ifade_baslangic, bitis, ham_blok))
            ifade_baslangic = bitis
            i = bitis
            continue

        i += 1

    return ifadeler

def sabit_mi(cekirdek: str) -> bool:
    if '=>' in cekirdek or not cekirdek.endswith(';'):
        return False
    bildirim_kismi = cekirdek.split('=', 1)[0]
    if '(' in bildirim_kismi:
        return False
    kelimeler = re.findall(r'\b[A-Za-z_]+\b', bildirim_kismi)
    if 'const' in kelimeler:
        return True
    if 'static' in kelimeler and 'readonly' in kelimeler:
        return True
    return False

def constlari_birlestir(sabitler, varsayilan_girinti="\t\t") -> str:
    """
    Sabitleri (const) analiz eder:
    - 'public const int A = 1;' gibi tekli veya çoklu sabit bildirimlerini yakalar.
    - Ardışık +1 artan sabitleri tek bir blokta virgülle alt alta birleştirir.
    - Tek kalan veya karmaşık ifade içeren sabitleri olduğu gibi korur.
    """
    atomlar = []

    for _, _, ham_sabit in sabitler:
        temiz = yorumlari_temizle(ham_sabit).strip().rstrip(';')
        girinti = varsayilan_girinti
        for s in ham_sabit.splitlines():
            if s.strip() and not s.lstrip().startswith("//"):
                girinti = re.match(r'^[ \t]*', s).group(0)
                break

        m = re.match(
            r'^(?P<head>(?:(?:public|private|protected|internal|new|const)\s+)*)'
            r'(?P<type>int|Int32|System\.Int32|byte|short|long|uint|ulong)\s+'
            r'(?P<rest>.+)$',
            temiz,
            re.DOTALL
        )
        if m and 'const' in m.group("head").split():
            raw_mods = m.group("head").split()
            access = [x for x in raw_mods if x in ("public", "private", "protected", "internal")]
            other = [x for x in raw_mods if x in ("new",)]
            mods = " ".join(access + other + ["const"])
            tip = m.group("type")

            ogeler_ham = [x.strip() for x in m.group("rest").split(',') if x.strip()]
            gecerli_ogeler = []
            hepsi_sayi = True
            for oge in ogeler_ham:
                m_oge = re.match(r'^([A-Za-z_]\w*)\s*=\s*\(?\s*(-?\d+|0x[0-9A-Fa-f]+)\s*\)?$', oge)
                if m_oge:
                    ad = m_oge.group(1)
                    val_str = m_oge.group(2)
                    val = int(val_str, 16) if val_str.lower().startswith("0x") else int(val_str)
                    gecerli_ogeler.append((ad, val, val_str))
                else:
                    hepsi_sayi = False
                    break

            if hepsi_sayi and gecerli_ogeler:
                for ad, val, val_str in gecerli_ogeler:
                    atomlar.append({
                        "tur": "sayi_const",
                        "mods": mods,
                        "tip": tip,
                        "ad": ad,
                        "val": val,
                        "val_str": val_str,
                        "girinti": girinti
                    })
                continue

        atomlar.append({
            "tur": "diger",
            "girinti": girinti,
            "ham": ham_sabit.rstrip('\r\n')
        })

    sonuc_bloklari = []
    i = 0
    n = len(atomlar)

    while i < n:
        item = atomlar[i]
        if item["tur"] != "sayi_const":
            sonuc_bloklari.append(item["ham"])
            i += 1
            continue

        grup = [item]
        j = i + 1
        while j < n:
            nxt = atomlar[j]
            if (
                nxt["tur"] == "sayi_const"
                and nxt["mods"] == item["mods"]
                and nxt["tip"] == item["tip"]
                and nxt["val"] == grup[-1]["val"] + 1
            ):
                grup.append(nxt)
                j += 1
            else:
                break

        g_girinti = item["girinti"]
        if len(grup) >= 2:
            ic_girinti = g_girinti + "\t"
            satirlar = [f"{g_girinti}{item['mods']} {item['tip']}"]
            for idx, g_item in enumerate(grup):
                son_karakter = ";" if idx == len(grup) - 1 else ","
                satirlar.append(f"{ic_girinti}{g_item['ad']} = {g_item['val_str']}{son_karakter}")
            sonuc_bloklari.append("\n".join(satirlar))
        else:
            sonuc_bloklari.append(f"{g_girinti}{item['mods']} {item['tip']} {item['ad']} = {item['val_str']};")

        i = j

    return "\n\n".join(sonuc_bloklari) + "\n"

def ayni_tipleri_birlestir(hedef_fieldlar, varsayilan_girinti="\t\t") -> str:
    gruplar = {}
    for _, _, oncelik, mods, tip, isimler in hedef_fieldlar:
        anahtar = (oncelik, mods, tip)
        if anahtar not in gruplar:
            gruplar[anahtar] = []
        gruplar[anahtar].extend(isimler)

    sonuc_bloklari = []
    onceki_oncelik = None
    ic_girinti = varsayilan_girinti + "\t"

    for (oncelik, mods, tip), isimler in sorted(gruplar.items(), key=lambda x: (x[0][0], x[0][1])):
        if onceki_oncelik is not None and oncelik != onceki_oncelik:
            sonuc_bloklari.append("\n")

        if len(isimler) == 1:
            sonuc_bloklari.append(f"{varsayilan_girinti}{mods} {tip} {isimler[0]};\n")
        else:
            govde = ",\n".join(f"{ic_girinti}{isim}" for isim in isimler)
            sonuc_bloklari.append(f"{varsayilan_girinti}{mods} {tip}\n{govde};\n")

        onceki_oncelik = oncelik

    return "".join(sonuc_bloklari)

def sinif_govdesini_duzenle(govde: str) -> str:
    ifadeler = ifadeleri_bul_ve_derinlik_hesapla(govde)
    sabitler = []
    private_fieldlar = []
    varsayilan_girinti = "\t\t"

    for bas, bit, ham_blok in ifadeler:
        temiz = yorumlari_temizle(ham_blok)
        if '=>' in temiz:
            continue

        # Attribute ([...]) içeren alanların bozulmaması için yerinde bırak
        if re.search(r'^\s*\[[^\]]+\]', temiz, flags=re.MULTILINE):
            continue

        cekirdek = temiz.strip()

        # 1. Öncelik: Sabitler (const / static readonly)
        if sabit_mi(cekirdek):
            # Satır sonu veya blok içi yorumlar temizlenirken satır sonu ';' korunmuş olmalı;
            # yorumları güvenli bir şekilde temizleyip tek parça temiz sabit bloğu al
            temiz_sabit = re.sub(r'//[^\n]*', '', ham_blok)
            temiz_sabit = re.sub(r'/\*[\s\S]*?\*/', '', temiz_sabit).strip()
            girinti = varsayilan_girinti
            for s in ham_blok.splitlines():
                if s.strip() and not s.lstrip().startswith("//"):
                    girinti = re.match(r'^[ \t]*', s).group(0)
                    break
            sabitler.append((bas, bit, f"{girinti}{temiz_sabit}\n"))
            continue

        # 2. Öncelik: Sadece ilkel tipteki private alanlar (bool, int, string ve dizileri)
        if '(' in cekirdek:
            continue

        m = FIELD_DOGRULA_RE.match(cekirdek)
        if m:
            tip = re.sub(r'\s+', '', m.group("type"))
            oncelik = TIP_ONCELIGI.get(tip, 99)
            if oncelik < 99:
                for satir in ham_blok.splitlines():
                    if satir.strip() and not satir.lstrip().startswith("//"):
                        varsayilan_girinti = re.match(r'^[ \t]*', satir).group(0)
                        break

                mods_ham = " ".join(m.group("mods").split())
                if not mods_ham:
                    mods = "private"
                elif "private" not in mods_ham.split():
                    mods = f"private {mods_ham}"
                else:
                    mods = mods_ham

                isimler = [x.strip() for x in m.group("names").split(',') if x.strip()]
                private_fieldlar.append((bas, bit, oncelik, mods, tip, isimler))

    if not sabitler and not private_fieldlar:
        return govde

    cikarilacaklar = (
        [(bas, bit) for bas, bit, _ in sabitler] +
        [(bas, bit) for bas, bit, _, _, _, _ in private_fieldlar]
    )
    cikarilacaklar.sort(key=lambda x: x[0])

    parcalar = []
    son_idx = 0
    for bas, bit in cikarilacaklar:
        parcalar.append(govde[son_idx:bas])
        bos_on = re.match(r'^([ \t]*\r?\n)*', govde[bas:bit]).group(0)
        parcalar.append(bos_on)
        son_idx = bit
    parcalar.append(govde[son_idx:])

    kalan_govde = "".join(parcalar)
    kalan_govde = re.sub(r'\n{3,}', '\n\n', kalan_govde).lstrip('\r\n')

    ust_bolumler = []

    if sabitler:
        ust_bolumler.append(constlari_birlestir(sabitler, varsayilan_girinti))

    if private_fieldlar:
        ust_bolumler.append(ayni_tipleri_birlestir(private_fieldlar, varsayilan_girinti))

    ust_blok = "\n".join(ust_bolumler)
    return f"\n{ust_blok}\n{kalan_govde}"

def siniflari_bul_ve_isle(icerik: str) -> str:
    yeni_icerik = icerik
    ofset = 0

    for m in re.finditer(r'\bclass\s+[A-Za-z_]\w*[^{;]*\{', icerik):
        acilis_pos = m.end() - 1 + ofset
        onceki_satir = yeni_icerik[yeni_icerik.rfind('\n', 0, acilis_pos) + 1:acilis_pos]
        if '//' in onceki_satir:
            continue

        derinlik = 0
        j = acilis_pos
        kapanis_pos = -1

        while j < len(yeni_icerik):
            ch = yeni_icerik[j]
            if ch == '/' and j + 1 < len(yeni_icerik) and yeni_icerik[j + 1] == '/':
                son = yeni_icerik.find('\n', j)
                j = len(yeni_icerik) if son == -1 else son + 1
                continue
            if ch == '/' and j + 1 < len(yeni_icerik) and yeni_icerik[j + 1] == '*':
                son = yeni_icerik.find('*/', j + 2)
                j = len(yeni_icerik) if son == -1 else son + 2
                continue
            if ch == '"':
                j += 1
                while j < len(yeni_icerik):
                    if yeni_icerik[j] == '\\':
                        j += 2
                        continue
                    if yeni_icerik[j] == '"':
                        j += 1
                        break
                    j += 1
                continue
            if ch == "'":
                j += 1
                while j < len(yeni_icerik):
                    if yeni_icerik[j] == '\\':
                        j += 2
                        continue
                    if yeni_icerik[j] == "'":
                        j += 1
                        break
                    j += 1
                continue
            if ch == '{':
                derinlik += 1
            elif ch == '}':
                derinlik -= 1
                if derinlik == 0:
                    kapanis_pos = j
                    break
            j += 1

        if kapanis_pos != -1:
            eski_govde = yeni_icerik[acilis_pos + 1:kapanis_pos]
            yeni_govde = sinif_govdesini_duzenle(eski_govde)
            if eski_govde != yeni_govde:
                yeni_icerik = (
                    yeni_icerik[:acilis_pos + 1]
                    + yeni_govde
                    + yeni_icerik[kapanis_pos:]
                )
                ofset += len(yeni_govde) - len(eski_govde)

    return yeni_icerik

def main():
    degisen = 0
    for kok, _, dosyalar in os.walk(HEDEF_KLASOR):
        for dosya in dosyalar:
            if dosya.endswith(".cs"):
                tam_yol = os.path.join(kok, dosya)
                with open(tam_yol, "r", encoding="utf-8-sig") as f:
                    icerik = f.read()

                yeni_icerik = siniflari_bul_ve_isle(icerik)
                if yeni_icerik != icerik:
                    with open(tam_yol, "w", encoding="utf-8") as f:
                        f.write(yeni_icerik)
                    degisen += 1
                    print(f"Düzenlendi: {dosya}")

    print(f"\nTamamlandı! Toplam {degisen} dosya güncellendi.")

if __name__ == "__main__":
    main()
