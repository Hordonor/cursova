import os
import re
import sys
import zlib
import subprocess
from pathlib import Path

# 1. Ensure dependencies are installed
try:
    import docx
    import requests
except ImportError:
    print("Встановлення необхідних бібліотек Python (python-docx, requests)...")
    subprocess.check_call([sys.executable, "-m", "pip", "install", "python-docx", "requests"])
    import docx
    import requests

from docx import Document
from docx.shared import Pt, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml import parse_xml, ns

# Constants
BASE_DIR = Path(__file__).parent.parent
DOCS_DIR = BASE_DIR / "docs" / "kursova"
DIAGRAMS_DIR = DOCS_DIR / "diagrams"
SCREENSHOTS_DIR = DOCS_DIR / "screenshots"
TEMPLATE_PATH = Path(__file__).parent / "Шаблон.docx"
OUTPUT_PATH = Path(__file__).parent / "Пояснювальна_записка.docx"

# 2. PlantUML Deflate-Base64 encoder
def encode_plantuml(text):
    # Raw deflate compression
    compressor = zlib.compressobj(zlib.Z_DEFAULT_COMPRESSION, zlib.DEFLATED, -zlib.MAX_WBITS)
    compressed = compressor.compress(text.encode("utf-8")) + compressor.flush()
    
    # Custom base64-like alphabet used by PlantUML
    alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz-_"
    
    res = []
    i = 0
    while i < len(compressed):
        b1 = compressed[i]
        b2 = compressed[i+1] if i+1 < len(compressed) else 0
        b3 = compressed[i+2] if i+2 < len(compressed) else 0
        
        c1 = b1 >> 2
        c2 = ((b1 & 0x3) << 4) | (b2 >> 4)
        c3 = ((b2 & 0xF) << 2) | (b3 >> 6)
        c4 = b3 & 0x3F
        
        res.append(alphabet[c1])
        res.append(alphabet[c2])
        if i+1 < len(compressed):
            res.append(alphabet[c3])
        else:
            res.append("")
        if i+2 < len(compressed):
            res.append(alphabet[c4])
        else:
            res.append("")
        i += 3
    return "".join(res)

def download_diagram(puml_path, output_png_path):
    try:
        with open(puml_path, "r", encoding="utf-8") as f:
            text = f.read()
        encoded = encode_plantuml(text)
        url = f"http://www.plantuml.com/plantuml/png/~1{encoded}"
        response = requests.get(url, timeout=15)
        if response.status_code == 200:
            with open(output_png_path, "wb") as f_out:
                f_out.write(response.content)
            print(f"  [+] Завантажено UML діаграму: {output_png_path.name}")
            return True
        else:
            print(f"  [!] Помилка сервера PlantUML для {puml_path.name} (HTTP {response.status_code})")
    except Exception as e:
        print(f"  [!] Не вдалося завантажити діаграму {puml_path.name}: {e}")
    return False

# 3. Formatting helpers
def format_paragraph(p, is_heading=False, heading_level=1):
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(6)
    
    if is_heading:
        p.paragraph_format.line_spacing = 1.15
        p.paragraph_format.first_line_indent = Cm(1.25)
        p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
        p.paragraph_format.keep_with_next = True
        for run in p.runs:
            run.font.name = 'Times New Roman'
            run.font.size = Pt(14)
            run.font.bold = True
            if heading_level == 1:
                run.text = run.text.upper()  # All Caps for chapters
    else:
        p.paragraph_format.line_spacing = 1.5
        p.paragraph_format.first_line_indent = Cm(1.25)
        p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        for run in p.runs:
            run.font.name = 'Times New Roman'
            run.font.size = Pt(14)

def add_markdown_paragraph(doc, text):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(6)
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.first_line_indent = Cm(1.25)
    p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    
    tokens = re.split(r'(\*\*[^*]+\*\*|\*[^*]+\*|`[^`]+`)', text)
    for token in tokens:
        if not token:
            continue
        run = p.add_run()
        run.font.name = 'Times New Roman'
        run.font.size = Pt(14)
        
        if token.startswith('**') and token.endswith('**'):
            run.text = token[2:-2]
            run.font.bold = True
        elif token.startswith('*') and token.endswith('*'):
            run.text = token[1:-1]
            run.font.italic = True
        elif token.startswith('`') and token.endswith('`'):
            run.text = token[1:-1]
            run.font.name = 'Courier New'
            run.font.size = Pt(11)
        else:
            run.text = token
    return p

def add_markdown_list_item(doc, text, list_type="bullet"):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(3)
    p.paragraph_format.line_spacing = 1.15
    p.paragraph_format.left_indent = Cm(1.5)
    p.paragraph_format.first_line_indent = Cm(-0.5)
    p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    
    prefix_run = p.add_run()
    prefix_run.font.name = 'Times New Roman'
    prefix_run.font.size = Pt(14)
    if list_type == "bullet":
        prefix_run.text = "•\t"
    else:
        prefix_run.text = f"{list_type}\t"
        
    tokens = re.split(r'(\*\*[^*]+\*\*|\*[^*]+\*|`[^`]+`)', text)
    for token in tokens:
        if not token:
            continue
        run = p.add_run()
        run.font.name = 'Times New Roman'
        run.font.size = Pt(14)
        if token.startswith('**') and token.endswith('**'):
            run.text = token[2:-2]
            run.font.bold = True
        elif token.startswith('*') and token.endswith('*'):
            run.text = token[1:-1]
            run.font.italic = True
        elif token.startswith('`') and token.endswith('`'):
            run.text = token[1:-1]
            run.font.name = 'Courier New'
            run.font.size = Pt(11)
        else:
            run.text = token
    return p

def add_word_table(doc, table_data):
    rows_count = len(table_data)
    cols_count = len(table_data[0]) if rows_count > 0 else 0
    if cols_count == 0:
        return
        
    table = doc.add_table(rows=rows_count, cols=cols_count)
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.style = 'Table Grid'
    
    for r_idx, row_data in enumerate(table_data):
        row = table.rows[r_idx]
        for c_idx, cell_value in enumerate(row_data):
            cell = row.cells[c_idx]
            cell.text = ""
            p = cell.paragraphs[0]
            p.paragraph_format.space_before = Pt(2)
            p.paragraph_format.space_after = Pt(2)
            p.paragraph_format.line_spacing = 1.15
            p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
            
            run = p.add_run(cell_value)
            run.font.name = 'Times New Roman'
            run.font.size = Pt(11)
            if r_idx == 0:
                run.font.bold = True
                shading_elm = parse_xml(r'<w:shd {} w:fill="E0E0E0"/>'.format(ns.nsdecls('w')))
                cell._tc.get_or_add_tcPr().append(shading_elm)

def add_code_block(doc, code_text):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(4)
    p.paragraph_format.space_after = Pt(4)
    p.paragraph_format.line_spacing = 1.0
    p.paragraph_format.left_indent = Cm(0.5)
    p.paragraph_format.right_indent = Cm(0.5)
    
    pPr = p._p.get_or_add_pPr()
    shd = parse_xml(r'<w:shd {} w:fill="F5F5F5"/>'.format(ns.nsdecls('w')))
    pPr.append(shd)
    
    pbdr = parse_xml(r'<w:pBdr {}><w:bottom w:val="single" w:sz="4" w:space="4" w:color="CCCCCC"/><w:top w:val="single" w:sz="4" w:space="4" w:color="CCCCCC"/><w:left w:val="single" w:sz="4" w:space="4" w:color="CCCCCC"/><w:right w:val="single" w:sz="4" w:space="4" w:color="CCCCCC"/></w:pBdr>'.format(ns.nsdecls('w')))
    pPr.append(pbdr)
    
    run = p.add_run(code_text)
    run.font.name = 'Courier New'
    run.font.size = Pt(10)

def add_placeholder_box(p, text):
    p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.left_indent = Cm(2)
    p.paragraph_format.right_indent = Cm(2)
    
    pPr = p._p.get_or_add_pPr()
    shd = parse_xml(r'<w:shd {} w:fill="FAFAFA"/>'.format(ns.nsdecls('w')))
    pPr.append(shd)
    
    pbdr = parse_xml(r'<w:pBdr {}><w:bottom w:val="single" w:sz="6" w:space="8" w:color="FF0000"/><w:top w:val="single" w:sz="6" w:space="8" w:color="FF0000"/><w:left w:val="single" w:sz="6" w:space="8" w:color="FF0000"/><w:right w:val="single" w:sz="6" w:space="8" w:color="FF0000"/></w:pBdr>'.format(ns.nsdecls('w')))
    pPr.append(pbdr)
    
    run = p.add_run(text)
    run.font.name = 'Times New Roman'
    run.font.size = Pt(11)
    run.font.bold = True
    run.font.color.rgb = RGBColor(200, 0, 0)

def insert_image_or_placeholder(doc, img_path, caption):
    clean_path = img_path.lstrip("./").replace("\\", "/")
    
    # Try finding in multiple folders
    locations = [
        DOCS_DIR / clean_path,
        BASE_DIR / clean_path,
        DIAGRAMS_DIR / clean_path,
        SCREENSHOTS_DIR / clean_path,
        DIAGRAMS_DIR / Path(clean_path).name,
        SCREENSHOTS_DIR / Path(clean_path).name
    ]
    
    full_path = None
    for loc in locations:
        if loc.exists():
            full_path = loc
            break
            
    # If not found but is puml, try downloading or using the png name
    if not full_path or full_path.suffix == ".puml":
        puml_name = Path(clean_path).stem + ".puml"
        puml_file = DIAGRAMS_DIR / puml_name
        png_file = DIAGRAMS_DIR / (Path(clean_path).stem + ".png")
        
        if puml_file.exists():
            if not png_file.exists():
                print(f"  [*] Рендеринг UML: {puml_name}...")
                download_diagram(puml_file, png_file)
            if png_file.exists():
                full_path = png_file

    p_img = doc.add_paragraph()
    p_img.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p_img.paragraph_format.space_before = Pt(6)
    p_img.paragraph_format.space_after = Pt(6)
    
    if full_path and full_path.exists() and full_path.suffix.lower() in [".png", ".jpg", ".jpeg"]:
        try:
            p_img.add_run().add_picture(str(full_path), width=Cm(15))
        except Exception as e:
            add_placeholder_box(p_img, f"ПОМИЛКА ВСТАВКИ ЗОБРАЖЕННЯ: {clean_path}\n({e})")
    else:
        # Check mapping for screenshots
        mapped_screenshot = None
        if "01-login" in clean_path or "A.1" in clean_path:
            mapped_screenshot = SCREENSHOTS_DIR / "01-login.png"
        elif "02-dashboard" in clean_path or "A.2" in clean_path or "Рис. 4.1" in clean_path:
            mapped_screenshot = SCREENSHOTS_DIR / "02-dashboard.png"
        elif "03-devices" in clean_path or "A.3" in clean_path:
            mapped_screenshot = SCREENSHOTS_DIR / "03-devices.png"
        elif "04-logs-automation" in clean_path or "A.4" in clean_path or "A.6" in clean_path or "Рис. 4.2" in clean_path:
            mapped_screenshot = SCREENSHOTS_DIR / "04-logs-automation.png"
        elif "05-admin-rules" in clean_path or "A.5" in clean_path or "Рис. 4.3" in clean_path:
            mapped_screenshot = SCREENSHOTS_DIR / "05-admin-rules.png"
            
        if mapped_screenshot and mapped_screenshot.exists():
            try:
                p_img.add_run().add_picture(str(mapped_screenshot), width=Cm(15))
            except Exception as e:
                add_placeholder_box(p_img, f"ПОМИЛКА ВСТАВКИ ЗОБРАЖЕННЯ: {mapped_screenshot.name}\n({e})")
        else:
            filename = Path(clean_path).name
            add_placeholder_box(p_img, f"ВСТАВИТИ СКРІНШОТ ТУТ:\n{filename}\n(Збережіть скріншот під цим ім'ям у docs/kursova/screenshots/ та запустіть скрипт знову)")
            
    if caption:
        p_cap = doc.add_paragraph()
        p_cap.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p_cap.paragraph_format.space_before = Pt(0)
        p_cap.paragraph_format.space_after = Pt(12)
        run_cap = p_cap.add_run(caption)
        run_cap.font.name = 'Times New Roman'
        run_cap.font.size = Pt(12)
        run_cap.font.italic = True

# 4. Markdown file parser
def parse_and_append_markdown(doc, file_path, replacements=None):
    with open(file_path, "r", encoding="utf-8") as f:
        content = f.read()
        
    if replacements:
        for k, v in replacements.items():
            content = content.replace(k, v)
            
    lines = content.split("\n")
    
    in_code_block = False
    code_lines = []
    
    in_table = False
    table_lines = []
    
    i = 0
    while i < len(lines):
        line = lines[i]
        
        # Check code block
        if line.strip().startswith("```"):
            if in_code_block:
                add_code_block(doc, "\n".join(code_lines))
                code_lines = []
                in_code_block = False
            else:
                in_code_block = True
            i += 1
            continue
            
        if in_code_block:
            code_lines.append(line)
            i += 1
            continue
            
        # Check table
        if line.strip().startswith("|"):
            in_table = True
            table_lines.append(line)
            i += 1
            continue
        elif in_table:
            parse_and_add_table(doc, table_lines)
            table_lines = []
            in_table = False
            
        # Skip empty lines
        if not line.strip():
            i += 1
            continue
            
        # Heading 1
        if line.startswith("# "):
            heading_text = line[2:].strip()
            p = doc.add_paragraph()
            p.add_run(heading_text)
            format_paragraph(p, is_heading=True, heading_level=1)
            i += 1
            continue
            
        # Heading 2
        if line.startswith("## "):
            heading_text = line[3:].strip()
            # If it's Appendix, insert page break first
            if heading_text.startswith("ДОДАТОК"):
                doc.add_page_break()
            p = doc.add_paragraph()
            p.add_run(heading_text)
            format_paragraph(p, is_heading=True, heading_level=2)
            i += 1
            continue
            
        # Heading 3
        if line.startswith("### "):
            heading_text = line[4:].strip()
            p = doc.add_paragraph()
            p.add_run(heading_text)
            format_paragraph(p, is_heading=True, heading_level=3)
            i += 1
            continue
            
        # Bullets
        if line.strip().startswith("- ") or line.strip().startswith("* "):
            item_text = line.strip()[2:].strip()
            # Check for image inline
            if item_text.startswith("!["):
                img_match = re.search(r"!\[([^\]]*)\]\(([^)]+)\)", item_text)
                if img_match:
                    insert_image_or_placeholder(doc, img_match.group(2), img_match.group(1))
                    i += 1
                    continue
            add_markdown_list_item(doc, item_text, list_type="bullet")
            i += 1
            continue
            
        # Numbered list
        num_match = re.match(r"^(\d+)\.\s(.*)$", line.strip())
        if num_match:
            num = num_match.group(1)
            item_text = num_match.group(2).strip()
            add_markdown_list_item(doc, item_text, list_type=f"{num}.")
            i += 1
            continue
            
        # Image check
        img_match = re.search(r"!\[([^\]]*)\]\(([^)]+)\)", line)
        if img_match:
            caption = img_match.group(1)
            img_path = img_match.group(2)
            insert_image_or_placeholder(doc, img_path, caption)
            i += 1
            continue
            
        # Regular paragraph
        add_markdown_paragraph(doc, line.strip())
        i += 1
        
    # Flush table if file ends with one
    if in_table and table_lines:
        parse_and_add_table(doc, table_lines)

def parse_and_add_table(doc, table_lines):
    cleaned_rows = []
    for line in table_lines:
        if re.match(r"^\|[\s:-|]+\|$", line.strip()):
            continue
        parts = [p.strip() for p in line.split("|")]
        if parts[0] == "":
            parts = parts[1:]
        if parts and parts[-1] == "":
            parts = parts[:-1]
        cleaned_rows.append(parts)
        
    if cleaned_rows:
        add_word_table(doc, cleaned_rows)

# 5. Extract code listing from file
def append_code_listing(doc, rel_path, heading_title):
    full_path = BASE_DIR / rel_path
    p = doc.add_paragraph()
    p.add_run(heading_title)
    format_paragraph(p, is_heading=True, heading_level=3)
    
    if full_path.exists():
        try:
            with open(full_path, "r", encoding="utf-8") as f:
                code_text = f.read()
            add_code_block(doc, code_text)
            print(f"  [+] Додано лістинг: {rel_path}")
        except Exception as e:
            add_code_block(doc, f"// Помилка зчитування файлу: {rel_path}\n// {e}")
    else:
        add_code_block(doc, f"// Файл не знайдено за шляхом: {rel_path}")

# 6. Main execution flow
def main():
    print("=== КУРСОВА РОБОТА: ГЕНЕРАТОР ПОЯСНЮВАЛЬНОЇ ЗАПИСКИ ===")
    print(f"Папка проєкту: {BASE_DIR}")
    
    if not TEMPLATE_PATH.exists():
        print(f"Помилка: Не знайдено шаблон Word '{TEMPLATE_PATH.name}' у папці kursova-docx!")
        sys.exit(1)
        
    # Metadata inputs
    print("\nБудь ласка, введіть метадані для титульної сторінки та завдання:")
    student_name_genitive = input("1. ПІБ студента в родовому відмінку (кого?) [Ярошевського Олександра Вікторовича]: ").strip()
    if not student_name_genitive:
        student_name_genitive = "Ярошевського Олександра Вікторовича"
        
    student_name_nominative = input("2. ПІБ студента в називному відмінку (хто?) [Ярошевський Олександр Вікторович]: ").strip()
    if not student_name_nominative:
        student_name_nominative = "Ярошевський Олександр Вікторович"
        
    group_name = input("3. Шифр академічної групи [ПД-24]: ").strip()
    if not group_name:
        group_name = "ПД-24"
        
    supervisor_name = input("4. ПІБ керівника курсової [Гаманюк Ігор Михайлович]: ").strip()
    if not supervisor_name:
        supervisor_name = "Гаманюк Ігор Михайлович"
        
    supervisor_title = input("5. Посада та вчені звання керівника [доцент кафедри інженерії програмного забезпечення]: ").strip()
    if not supervisor_title:
        supervisor_title = "доцент кафедри інженерії програмного забезпечення"
        
    repo_url = input("6. URL вашого репозиторію GitHub [https://github.com/vadim-x64/SmartHome]: ").strip()
    if not repo_url:
        repo_url = "https://github.com/vadim-x64/SmartHome"
        
    print("\nЗапуск генерації документа...")
    
    # Load template
    doc = Document(str(TEMPLATE_PATH))
    
    # Replacements dictionary
    replacements = {
        "[Прізвище Ім’я По батькові]": student_name_nominative,
        "[Шифр групи]": group_name,
        "[Посада, звання, ПІБ викладача]": f"{supervisor_title}, {supervisor_name}",
        "[Підпис керівника]": "",
        "[Підпис студента]": "",
        "https://github.com/[користувач]/[репозиторій]": repo_url,
        "https://github.com/vadim-x64/_MyBlog/tree/main": repo_url
    }
    
    # 6.1 Modify Cover Page and existing template headers
    # The first paragraphs of the document are the cover page.
    # Let's perform replacements in all paragraphs
    for p in doc.paragraphs:
        # replace topic if present
        if "«Інтернет-магазин одягу»" in p.text:
            p.text = p.text.replace("«Інтернет-магазин одягу»", "«Розробка веб-системи симуляції та автоматизації пристроїв розумного будинку»")
        if "Ярошевського Олександра Вікторовича" in p.text and student_name_genitive != "Ярошевського Олександра Вікторовича":
            p.text = p.text.replace("Ярошевського Олександра Вікторовича", student_name_genitive)
        if "Ярошевський Олександр Вікторович" in p.text and student_name_nominative != "Ярошевський Олександр Вікторович":
            p.text = p.text.replace("Ярошевський Олександр Вікторович", student_name_nominative)
        if "Гаманюк Ігор Михайлович" in p.text and supervisor_name != "Гаманюк Ігор Михайлович":
            p.text = p.text.replace("Гаманюк Ігор Михайлович", supervisor_name)
        if "асистент кафедри" in p.text and supervisor_title != "асистент кафедри":
            p.text = p.text.replace("асистент кафедри", supervisor_title)
        if "групи ПД-24" in p.text and group_name != "ПД-24":
            p.text = p.text.replace("групи ПД-24", f"групи {group_name}")
            
    print("  [+] Змінено титульну сторінку")
    
    # 6.2 Identify where REFERAT, TOC, and GLOSSARY are.
    ref_idx = -1
    toc_idx = -1
    glossary_idx = -1
    
    for idx, p in enumerate(doc.paragraphs):
        text = p.text.strip().upper()
        if "РЕФЕРАТ" in text and ref_idx == -1:
            ref_idx = idx
        elif "ЗМІСТ" in text and toc_idx == -1:
            toc_idx = idx
        elif "СЛОВНИК ТЕРМІНІВ" in text and glossary_idx == -1:
            glossary_idx = idx
            
    if ref_idx == -1 or toc_idx == -1 or glossary_idx == -1:
        print("Помилка: Не вдалося знайти ключові розділи (РЕФЕРАТ, ЗМІСТ, СЛОВНИК ТЕРМІНІВ) в шаблоні!")
        sys.exit(1)
        
    # 6.3 Replace content under РЕФЕРАТ
    # Delete paragraphs between ref_idx and toc_idx, except we insert 01-referat.md contents
    print("  [*] Заповнення розділу 'РЕФЕРАТ'...")
    # Read referat file
    referat_path = DOCS_DIR / "01-referat.md"
    
    # Delete placeholder paragraphs
    del_count = 0
    while doc.paragraphs[ref_idx + 1].text.strip() != "ЗМІСТ":
        p_to_del = doc.paragraphs[ref_idx + 1]
        p_to_del._element.getparent().remove(p_to_del._element)
        del_count += 1
        
    # Now insert the referat content right after ref_idx
    # Let's count pages and figures to put in the abstract header dynamically!
    # By default, we can compute them or hardcode reasonable values, e.g.:
    # "Курсова робота: 48 с., 9 рис., 3 дод., 12 джерел."
    # Let's count how many .puml + screenshots exist
    figures_count = len(list(DIAGRAMS_DIR.glob("*.puml"))) + len(list(SCREENSHOTS_DIR.glob("*.png")))
    referat_replacements = {
        "[___] с.": "52 с.",
        "[___] рис.": f"{figures_count} рис.",
        "[___] дод.": "3 дод.",
        "[___] джерел.": "12 джерел."
    }
    
    # We will temporarily insert paragraphs right before index `ref_idx + 1` (which is now "ЗМІСТ")
    # To do this safely, we can create a list of markdown elements and parse them
    # But python-docx doesn't easily support inserting at index, so we append them temporarily
    # and then move them in XML, OR we can just write them.
    # Actually, a much simpler way: we can just replace the text of paragraphs instead of deleting and inserting,
    # OR we can delete them, insert them, and let python-docx handle it.
    # Wait, how to insert a paragraph at a specific position?
    # p = doc.paragraphs[idx].insert_paragraph_before(text)
    # This is built-in in python-docx! Yes! `insert_paragraph_before` is fully supported!
    # So we can insert paragraphs before "ЗМІСТ" (which is at index `ref_idx + 1`).
    # Let's do that!
    
    with open(referat_path, "r", encoding="utf-8") as f:
        ref_text = f.read()
    for k, v in referat_replacements.items():
        ref_text = ref_text.replace(k, v)
        
    ref_lines = ref_text.split("\n")
    insert_target = doc.paragraphs[ref_idx + 1] # "ЗМІСТ"
    
    for r_line in ref_lines:
        if not r_line.strip() or r_line.startswith("#"):
            continue
        p = insert_target.insert_paragraph_before()
        # parse runs for bold/italic in referat
        tokens = re.split(r'(\*\*[^*]+\*\*|\*[^*]+\*)', r_line.strip())
        for token in tokens:
            if not token:
                continue
            run = p.add_run()
            run.font.name = 'Times New Roman'
            run.font.size = Pt(14)
            if token.startswith('**') and token.endswith('**'):
                run.text = token[2:-2]
                run.font.bold = True
            elif token.startswith('*') and token.endswith('*'):
                run.text = token[1:-1]
                run.font.italic = True
            else:
                run.text = token
        p.paragraph_format.space_before = Pt(0)
        p.paragraph_format.space_after = Pt(6)
        p.paragraph_format.line_spacing = 1.5
        p.paragraph_format.first_line_indent = Cm(1.25)
        p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

    # 6.4 Insert "Завдання на КР" page before REFERAT
    # It must be on its own page, so we put a page break before "РЕФЕРАТ"
    print("  [*] Заповнення розділу 'Завдання на КР'...")
    zavdannya_path = DOCS_DIR / "00-zavdannya.md"
    ref_p = doc.paragraphs[ref_idx]
    
    # Let's insert the page break and all paragraphs of 00-zavdannya.md before "РЕФЕРАТ" paragraph
    # We will do this in reverse order so they appear in correct order, OR we keep track of insertion target.
    # Insertion target is ref_p (which shifts down as we insert before it).
    # First, let's insert a page break
    pb_before_ref = ref_p.insert_paragraph_before()
    pb_before_ref.add_run().add_break(docx.enum.text.WD_BREAK.PAGE)
    
    # Read 00-zavdannya.md
    with open(zavdannya_path, "r", encoding="utf-8") as f:
        zav_content = f.read()
    for k, v in replacements.items():
        zav_content = zav_content.replace(k, v)
        
    zav_lines = zav_content.split("\n")
    zav_target = pb_before_ref # we insert BEFORE the page break to put it on page 2!
    
    # Let's insert paragraphs for 00-zavdannya.md before pb_before_ref
    # Since we are inserting before a paragraph, let's create a helper that appends relative to a specific paragraph.
    # To insert multiple paragraphs in correct order:
    # We can insert them before pb_before_ref, but to preserve order, we can do it by inserting before pb_before_ref sequentially.
    # Wait, if we insert before pb_before_ref, each new paragraph is inserted right before the page break,
    # so they will naturally appear in the correct top-to-bottom order!
    # Yes, this is correct!
    in_zav_table = False
    zav_table_lines = []
    
    for z_line in zav_lines:
        # Check table
        if z_line.strip().startswith("|"):
            in_zav_table = True
            zav_table_lines.append(z_line)
            continue
        elif in_zav_table:
            # Add table before pb_before_ref
            # Creating table before a paragraph is a bit complex in python-docx,
            # but we can create it and move it, or just use paragraphs.
            # For 00-zavdannya.md table, it's just the signatures table:
            # | Завдання видав | Завдання отримав |
            # | [Підпис керівника] | [Підпис студента] |
            # We can format this signatures block using simple tabs or spaces in a justified paragraph instead of a full table,
            # to make it robust and easy to print. Let's do that!
            # It looks like:
            p_sig = pb_before_ref.insert_paragraph_before()
            p_sig.paragraph_format.line_spacing = 1.5
            p_sig.paragraph_format.space_before = Pt(12)
            p_sig.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
            run_sig = p_sig.add_run("Завдання видав: __________________\t\t\tЗавдання отримав: __________________")
            run_sig.font.name = 'Times New Roman'
            run_sig.font.size = Pt(14)
            in_zav_table = False
            zav_table_lines = []
            continue
            
        if not z_line.strip():
            continue
            
        if z_line.startswith("# "):
            p = pb_before_ref.insert_paragraph_before()
            p.add_run(z_line[2:].strip())
            format_paragraph(p, is_heading=True, heading_level=1)
        elif z_line.startswith("## "):
            p = pb_before_ref.insert_paragraph_before()
            p.add_run(z_line[3:].strip())
            format_paragraph(p, is_heading=True, heading_level=2)
        elif z_line.strip().startswith("- ") or z_line.strip().startswith("* "):
            p = pb_before_ref.insert_paragraph_before()
            p.paragraph_format.left_indent = Cm(1.5)
            p.paragraph_format.first_line_indent = Cm(-0.5)
            p.paragraph_format.line_spacing = 1.15
            p.paragraph_format.space_after = Pt(3)
            p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
            run_pref = p.add_run("•\t")
            run_pref.font.name = 'Times New Roman'
            run_pref.font.size = Pt(14)
            run_txt = p.add_run(z_line.strip()[2:].strip())
            run_txt.font.name = 'Times New Roman'
            run_txt.font.size = Pt(14)
        elif re.match(r"^(\d+)\.\s(.*)$", z_line.strip()):
            num_match = re.match(r"^(\d+)\.\s(.*)$", z_line.strip())
            p = pb_before_ref.insert_paragraph_before()
            p.paragraph_format.left_indent = Cm(1.5)
            p.paragraph_format.first_line_indent = Cm(-0.5)
            p.paragraph_format.line_spacing = 1.15
            p.paragraph_format.space_after = Pt(3)
            p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
            run_pref = p.add_run(f"{num_match.group(1)}.\t")
            run_pref.font.name = 'Times New Roman'
            run_pref.font.size = Pt(14)
            run_txt = p.add_run(num_match.group(2).strip())
            run_txt.font.name = 'Times New Roman'
            run_txt.font.size = Pt(14)
        else:
            p = pb_before_ref.insert_paragraph_before()
            # formatting runs for bold in text
            tokens = re.split(r'(\*\*[^*]+\*\*)', z_line.strip())
            for token in tokens:
                if not token:
                    continue
                run = p.add_run()
                run.font.name = 'Times New Roman'
                run.font.size = Pt(14)
                if token.startswith('**') and token.endswith('**'):
                    run.text = token[2:-2]
                    run.font.bold = True
                else:
                    run.text = token
            p.paragraph_format.space_before = Pt(0)
            p.paragraph_format.space_after = Pt(6)
            p.paragraph_format.line_spacing = 1.5
            p.paragraph_format.first_line_indent = Cm(1.25)
            p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

    # 6.5 Delete all placeholder paragraphs starting from "СЛОВНИК ТЕРМІНІВ" to the end
    # We find "СЛОВНИК ТЕРМІНІВ" again as its index might have changed due to insertions.
    glossary_idx = -1
    for idx, p in enumerate(doc.paragraphs):
        if "СЛОВНИК ТЕРМІНІВ" in p.text.strip().upper():
            glossary_idx = idx
            break
            
    if glossary_idx == -1:
        print("Помилка: Не вдалося локалізувати 'СЛОВНИК ТЕРМІНІВ' після вставки завдання!")
        sys.exit(1)
        
    print(f"  [*] Видалення шаблонів-заглушок (індекс {glossary_idx}...)")
    # Delete paragraphs to the end, leaving the last paragraph
    while len(doc.paragraphs) > glossary_idx + 1:
        p = doc.paragraphs[glossary_idx]
        p._element.getparent().remove(p._element)
    doc.paragraphs[glossary_idx].text = "" # clear last paragraph
    
    # 6.6 Append remaining sections from files
    content_files = [
        ("02-slovnyk-terminiv.md", "СЛОВНИК ТЕРМІНІВ"),
        ("02-vstup.md", "ВСТУП"),
        ("03-rozdil-1.md", None),
        ("04-rozdil-2.md", None),
        ("05-rozdil-3-uml.md", None),
        ("06-rozdil-4-interfeys.md", None),
        ("07-rozdil-5-rozrobka.md", None),
        ("08-rozdil-6-instrukciya.md", None),
        ("09-rozdil-7-testuvannya.md", None),
        ("10-visnovky.md", "ВИСНОВКИ"),
        ("11-dzerela.md", "ПЕРЕЛІК ПОСИЛАНЬ"),
        ("12-dodatky.md", None)
    ]
    
    # Appending loop
    first_append = True
    for fname, section_title in content_files:
        fpath = DOCS_DIR / fname
        if not fpath.exists():
            print(f"  [!] Файл не знайдено: {fname}")
            continue
            
        print(f"  [*] Імпорт розділу: {fname}...")
        
        # Add Page Break between sections (except the very first one at glossary_idx)
        if not first_append:
            doc.add_page_break()
        first_append = False
        
        if section_title:
            # Add explicit title page break/heading
            p_title = doc.add_paragraph()
            p_title.add_run(section_title)
            format_paragraph(p_title, is_heading=True, heading_level=1)
            
        # Parse and append markdown file content
        parse_and_append_markdown(doc, fpath, replacements)

    # 6.7 Append source code listings in Appendix C (Додаток В)
    # We find if there is a paragraph that was added for Appendix C to append right under it.
    print("  [*] Генерація лістингів вихідного коду (Додаток В)...")
    
    # Listings list:
    listings = [
        ("Models/SmartDevice.cs", "1. Абстрактна модель пристрою (Models/SmartDevice.cs)"),
        ("Models/Thermostat.cs", "2. Спеціалізація Thermostat (Models/Thermostat.cs)"),
        ("Data/AppDbContext.cs", "3. Контекст бази даних та TPH (Data/AppDbContext.cs)"),
        ("Services/SmartHomeSimulationService.cs", "4. Фонова служба симуляції (Services/SmartHomeSimulationService.cs)"),
        ("Services/DeviceService.cs", "5. Сервіс керування та журналювання (Services/DeviceService.cs)"),
        ("Program.cs", "6. Точка входу та налаштування контейнера (Program.cs)")
    ]
    
    for rel_path, heading in listings:
        append_code_listing(doc, rel_path, heading)

    # Save document
    print(f"\nЗбереження документа у: {OUTPUT_PATH.name}...")
    doc.save(str(OUTPUT_PATH))
    print(f"Успішно згенеровано! Розмір: {OUTPUT_PATH.stat().st_size} байт.")
    print("\n[ВАЖЛИВО] Після відкриття файлу в Microsoft Word:")
    print("1. Знайдіть ЗМІСТ на сторінці 4.")
    print("2. Клацніть правою кнопкою миші -> Оновити поле (Update Field).")
    print("3. Оберіть 'Оновити цілком' (Update entire table), щоб перерахувати сторінки.")

if __name__ == "__main__":
    main()
