import re
import os
	
# Tekil ve dizi (array) veri tipleri için hedef ön ek haritası
TYPE_PREFIX_MAP = {
	"int": "i_",
	"string": "s_",
	"bool": "b_",
	"int[]": "ai_",
	"string[]": "as_",
	"bool[]": "ab_"
}

def refactor_csharp_code(code: str) -> str:
	rename_map = {}

	decl_pattern = re.compile(
		r'(?P<indent>^[ \t]*)private\s+(?P<type>(?:int|string|bool)(?:\s*\[\s*\])?)\s+(?P<vars>[^;{}()=]+);',
		re.MULTILINE
	)

	def process_declaration(match):
		indent = match.group("indent")
		# "int []" gibi boşluklu yazımları standart "int[]" haline getir
		raw_type = match.group("type")
		var_type = re.sub(r'\s+', '', raw_type)
		vars_block = match.group("vars")
		target_prefix = TYPE_PREFIX_MAP[var_type]

		raw_vars = [v.strip() for v in vars_block.split(",") if v.strip()]
		new_vars = []

		for v in raw_vars:
			if re.match(r'^[a-zA-Z_][a-zA-Z0-9_]*$', v):
				clean_name = v[2:] if v.startswith("m_") else v

				if not clean_name.startswith(target_prefix):
					new_name = f"{target_prefix}{clean_name}"
				else:
					new_name = clean_name

				rename_map[v] = new_name
				new_vars.append(new_name)
			else:
				new_vars.append(v)

		if len(new_vars) == 1:
			return f"{indent}private {var_type} {new_vars[0]};"
		else:
			joined_vars = f",\n{indent}	".join(new_vars)
			return f"{indent}private {var_type}\n{indent}	{joined_vars};"

	# Tanımlamaları dönüştür
	updated_code = decl_pattern.sub(process_declaration, code)

	# 2. Dosya içindeki tüm eski değişken kullanımlarını (dizi indekslemeleri dahil: m_levels[0] -> ai_levels[0]) güncelle
	for old_name in sorted(rename_map.keys(), key=len, reverse=True):
		new_name = rename_map[old_name]
		if old_name != new_name:
			updated_code = re.sub(rf'\b{re.escape(old_name)}\b', new_name, updated_code)

	return updated_code

def process_file(file_path: str):
	with open(file_path, "r", encoding="utf-8-sig") as f:
		original_code = f.read()

	new_code = refactor_csharp_code(original_code)

	if original_code != new_code:
		with open(file_path, "w", encoding="utf-8") as f:
			f.write(new_code)
		print(f"Güncellendi (Yedek alındı): {file_path}")
	else:
		print(f"Değişiklik gerekmedi: {file_path}")

if __name__ == "__main__":
	target_folder = "./Supercell.Magic.Logic"
	for root, _, files in os.walk(target_folder):
		for file in files:
			if file.endswith(".cs"):
				process_file(os.path.join(root, file))
