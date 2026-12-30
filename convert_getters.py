import os
import re

HEDEF_KLASOR = "./Supercell.Magic.Logic"

# Tek satırlı 'return <ifade>;' gövdesine sahip metotları yakalar ve expression-bodied (=>) biçimine çevirir.
# Yorumları, attribute'ları, parametreleri ve çok satırlı imzaları güvenli şekilde korur.
GETTER_METOT_RE = re.compile(
    r'(?P<indent>^[ \t]*)'
    r'(?P<sig>(?:(?:public|private|protected|internal|static|virtual|override|sealed|new|readonly|extern|unsafe)\s+)+'
    r'[A-Za-z_][\w<>\[\], ?\.]*\s+[A-Za-z_]\w*\s*\([^\{\};]*?\))'
    r'\s*\{\s*'
    r'return\s+(?P<expr>[^;\{\}]+?)\s*;'
    r'\s*\}',
    re.MULTILINE | re.DOTALL
)

def tek_satir_return_donustur(icerik: str) -> str:
    """
    Sadece tek bir 'return <ifade>;' içeren metotları:
        public string GetIconLayer0() =>
            s_iconLayer0;
    biçimine dönüştürür. İçinde yorum satırı olan veya birden fazla deyim içeren
    metotlara güvenlik amacıyla dokunmaz.
    """
    def degistir(m: re.Match) -> str:
        tam_blok = m.group(0)
        # Metot gövdesinde yorum varsa kaybetmemek için dokunma
        if '//' in tam_blok or '/*' in tam_blok:
            return tam_blok

        indent = m.group("indent")
        sig = " ".join(m.group("sig").split())
        expr = " ".join(m.group("expr").split())

        return f"{indent}{sig} =>\n{indent}\t{expr};"

    return GETTER_METOT_RE.sub(degistir, icerik)

def main():
    degisen = 0
    for kok, _, dosyalar in os.walk(HEDEF_KLASOR):
        for dosya in dosyalar:
            if dosya.endswith(".cs"):
                tam_yol = os.path.join(kok, dosya)
                with open(tam_yol, "r", encoding="utf-8-sig") as f:
                    icerik = f.read()

                yeni_icerik = tek_satir_return_donustur(icerik)
                if yeni_icerik != icerik:
                    with open(tam_yol, "w", encoding="utf-8") as f:
                        f.write(yeni_icerik)
                    degisen += 1
                    print(f"Düzenlendi: {dosya}")

    print(f"\nTamamlandı! Toplam {degisen} dosya güncellendi.")

if __name__ == "__main__":
    main()
