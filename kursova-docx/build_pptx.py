import os
import re
import sys
import subprocess
from pathlib import Path

# 1. Ensure pptx is installed
try:
    from pptx import Presentation
    from pptx.util import Inches, Pt
except ImportError:
    print("Встановлення бібліотеки python-pptx...")
    subprocess.check_call([sys.executable, "-m", "pip", "install", "python-pptx"])
    from pptx import Presentation
    from pptx.util import Inches, Pt

# Constants
BASE_DIR = Path(__file__).parent.parent
DOCS_DIR = BASE_DIR / "docs" / "kursova"
DIAGRAMS_DIR = DOCS_DIR / "diagrams"
SCREENSHOTS_DIR = DOCS_DIR / "screenshots"
TEMPLATE_PATH = Path(__file__).parent / "ШАБЛОН_ПРЕЗЕНТАЦІЇ.pptx"
OUTPUT_PATH = Path(__file__).parent / "Презентація_курсової.pptx"

def replace_text_in_shape(shape, search_text, replace_text):
    replaced = False
    
    # 1. Check regular text boxes
    if shape.has_text_frame:
        for paragraph in shape.text_frame.paragraphs:
            if search_text in paragraph.text:
                new_text = paragraph.text.replace(search_text, replace_text)
                if len(paragraph.runs) > 0:
                    # Replace in first run, clear subsequent runs to preserve formatting
                    paragraph.runs[0].text = new_text
                    for r in paragraph.runs[1:]:
                        r.text = ""
                else:
                    paragraph.text = new_text
                replaced = True
                
    # 2. Check table shapes
    elif shape.has_table:
        for row in shape.table.rows:
            for cell in row.cells:
                if cell.text_frame:
                    for paragraph in cell.text_frame.paragraphs:
                        if search_text in paragraph.text:
                            new_text = paragraph.text.replace(search_text, replace_text)
                            if len(paragraph.runs) > 0:
                                paragraph.runs[0].text = new_text
                                for r in paragraph.runs[1:]:
                                    r.text = ""
                            else:
                                paragraph.text = new_text
                            replaced = True
    return replaced

def fill_body_placeholder(slide, body_text, font_size=16):
    # Try to find a content/body placeholder shape (type 2 or 7) that is NOT the title
    title_shape = slide.shapes.title if slide.shapes.title else None
    for shape in slide.shapes:
        if shape == title_shape:
            continue
        if shape.is_placeholder:
            p_type = shape.placeholder_format.type
            # 2 = Body, 7 = Object (typically holds content/lists)
            if p_type == 2 or p_type == 7:
                shape.text_frame.text = body_text
                for paragraph in shape.text_frame.paragraphs:
                    paragraph.font.name = 'Arial'
                    paragraph.font.size = Pt(font_size)
                return True
                
    # Fallback to any non-title text box if placeholder not explicitly marked
    for shape in slide.shapes:
        if shape == title_shape:
            continue
        if shape.has_text_frame and shape.text_frame.text.strip() == "":
            shape.text_frame.text = body_text
            for paragraph in shape.text_frame.paragraphs:
                paragraph.font.name = 'Arial'
                paragraph.font.size = Pt(font_size)
            return True
            
    return False

def hide_placeholder_by_text(slide, search_text):
    for shape in slide.shapes:
        if shape.has_text_frame and search_text in shape.text_frame.text:
            shape.left = Inches(-20)
            shape.top = Inches(-20)

def main():
    print("=== КУРСОВА РОБОТА: ГЕНЕРАТОР ПРЕЗЕНТАЦІЇ ===")
    
    if not TEMPLATE_PATH.exists():
        print(f"Помилка: Не знайдено шаблон презентації '{TEMPLATE_PATH.name}'!")
        sys.exit(1)
        
    # Ask for metadata (matching build_docx.py defaults)
    student_name = input("1. ПІБ студента [Ярошевський Олександр Вікторович]: ").strip()
    if not student_name:
        student_name = "Ярошевський Олександр Вікторович"
        
    group_name = input("2. Шифр академічної групи [ПД-24]: ").strip()
    if not group_name:
        group_name = "ПД-24"
        
    supervisor_name = input("3. ПІБ керівника курсової [Гаманюк Ігор Михайлович]: ").strip()
    if not supervisor_name:
        supervisor_name = "Гаманюк Ігор Михайлович"
        
    supervisor_title = input("4. Посада керівника [доцент кафедри інженерії програмного забезпечення]: ").strip()
    if not supervisor_title:
        supervisor_title = "доцент кафедри інженерії програмного забезпечення"
        
    print("\nГенерація презентації...")
    prs = Presentation(str(TEMPLATE_PATH))
    
    # Slide dimensions
    slide_w = prs.slide_width
    slide_h = prs.slide_height
    
    # ----------------------------------------------------
    # Slide 1: Cover Page
    # ----------------------------------------------------
    slide1 = prs.slides[0]
    for shape in slide1.shapes:
        replace_text_in_shape(shape, "ТЕМА КУРСОВОЇ РОБОТИ", "Розробка веб-системи симуляції та автоматизації пристроїв розумного будинку")
        
        # Order is critical to prevent student_name -> supervisor_name double replacements
        replace_text_in_shape(shape, "Ярошевський Олександр Вікторович", supervisor_name)
        replace_text_in_shape(shape, "асистент кафедри Інженерії програмного забезпечення", supervisor_title)
        
        replace_text_in_shape(shape, "Іванов Іван Іванович", student_name)
        replace_text_in_shape(shape, "ПД-44", group_name)
        replace_text_in_shape(shape, "Київ - 2026", "Київ - 2026")
    print("  [+] Слайд 1 (Титульний) заповнено")
    
    # ----------------------------------------------------
    # Slide 2: Goals & Scope
    # ----------------------------------------------------
    slide2 = prs.slides[1]
    for shape in slide2.shapes:
        replace_text_in_shape(shape, "Мета роботи", 
                              "Мета роботи: розробити веб-систему симуляції та автоматизації пристроїв розумного будинку на C# / ASP.NET Core із збереженням стану у SQLite та фоновою симуляцією кліматичних параметрів.")
        replace_text_in_shape(shape, "Об’єкт дослідження", 
                              "Об’єкт дослідження: процеси керування та імітації роботи побутових IoT-пристроїв (освітлення, клімат, вентиляція, замок).")
        replace_text_in_shape(shape, "Предмет дослідження", 
                              "Предмет дослідження: методи та засоби об’єктно-орієнтованого проектування веб-системи з правилами автоматизації типу «якщо — то».")
    print("  [+] Слайд 2 (Мета та об'єкт) оновлено")
    
    # ----------------------------------------------------
    # Slide 3: Analogs Comparison (Table Cell Replacement)
    # ----------------------------------------------------
    slide3 = prs.slides[2]
    # Replace headers first
    for shape in slide3.shapes:
        replace_text_in_shape(shape, "Ваше ПЗ", "SmartHome (наше ПЗ)")
        replace_text_in_shape(shape, "Аналог 1", "Home Assistant / Google Home")
        
    # Now replace table contents by targeting specific columns to prevent collision
    for shape in slide3.shapes:
        if shape.has_table:
            # Table cell contents replacement
            for row_idx, row in enumerate(shape.table.rows):
                for col_idx, cell in enumerate(row.cells):
                    text = cell.text_frame.text.strip()
                    if "Текст цього стовпчика" in text:
                        if col_idx == 1: # Column for our software
                            cell.text_frame.text = (
                                "• Повністю віртуальна симуляція (не вимагає реального заліза)\n"
                                "• Вбудована Rules Engine для автоматизації пристроїв\n"
                                "• Локальна база даних SQLite у файлі проєкту\n"
                                "• Легкість розгортання та швидка демонстрація"
                            )
                        elif col_idx == 2: # Column for analogs
                            cell.text_frame.text = (
                                "• Вимагають встановлення сервера або хмарної інфраструктури\n"
                                "• Орієнтовані на фізичні комерційні IoT-пристрої\n"
                                "• Набагато складніші для модифікації та захисту роботи"
                            )
                        for p in cell.text_frame.paragraphs:
                            for r in p.runs:
                                r.font.name = 'Arial'
                                r.font.size = Pt(13)
                    elif "червоним" in text:
                        cell.text_frame.text = "" # Clean instruction cell
    print("  [+] Слайд 3 (Порівняльний аналіз) оновлено")
    
    # ----------------------------------------------------
    # Slide 4: Software Requirements
    # ----------------------------------------------------
    slide4 = prs.slides[3]
    # Fix spacing typo in the slide title
    for shape in slide4.shapes:
        replace_text_in_shape(shape, "ВИМОГИ ДО ПРОГР АМНОГО ЗАБЕЗПЕЧЕННЯ", "ВИМОГИ ДО ПРОГРАМНОГО ЗАБЕЗПЕЧЕННЯ")
        
    for shape in slide4.shapes:
        replace_text_in_shape(shape, "Функціональні вимоги:", 
                              "Функціональні вимоги:\n"
                              "• Реєстрація та вхід користувачів із ролями Admin/User\n"
                              "• Керування станом пристроїв через веб-панель\n"
                              "• CRUD операції для правил автоматизації (Admin)\n"
                              "• Фонова симуляція клімату кожні 5 секунд\n"
                              "• Фільтрація та очищення журналу логів")
        replace_text_in_shape(shape, "Нефункціональні вимоги:", 
                              "Нефункціональні вимоги:\n"
                              "• Кросплатформна робота (.NET 8.0)\n"
                              "• Зберігання конфігурацій та стану в SQLite\n"
                              "• Cookie-автентифікація з хешуванням PBKDF2\n"
                              "• Адаптивний інтерфейс Bootstrap 5.3 (темна тема)\n"
                              "• Ізоляція бізнес-логіки через Service Layer")
    print("  [+] Слайд 4 (Вимоги до ПЗ) оновлено")
    
    # ----------------------------------------------------
    # Slide 5: Tech Stack
    # ----------------------------------------------------
    slide5 = prs.slides[4]
    # Fix typo in title
    for shape in slide5.shapes:
        replace_text_in_shape(shape, "ПРОГР АМНІ ЗАСОБИ РЕАЛІЗАЦІЇ", "ПРОГРАМНІ ЗАСОБИ РЕАЛІЗАЦІЇ")
        
    # Populate the empty body placeholder
    stack_text = (
        "• Мова програмування: C# 12\n"
        "• Веб-платформа: ASP.NET Core 8.0 Razor Pages\n"
        "• Рівень доступу до даних: EF Core 8 (стратегія Table-Per-Hierarchy)\n"
        "• База даних: Реляційна вбудована СУБД SQLite (smarthome.db)\n"
        "• Фронтенд: HTML5, CSS3 (glassmorphism), Bootstrap 5.3, Font Awesome\n"
        "• Фонова симуляція: BackgroundService (Hosted Service)\n"
        "• Проєктування діаграм: PlantUML"
    )
    fill_body_placeholder(slide5, stack_text, font_size=16)
    print("  [+] Слайд 5 (Програмні засоби) заповнено")
    
    # ----------------------------------------------------
    # Slide 6: Use Case Diagram
    # ----------------------------------------------------
    slide6 = prs.slides[5]
    for shape in slide6.shapes:
        replace_text_in_shape(shape, "НАЗВА ДІАГР АМИ", "ДІАГРАМА ВАРІАНТІВ ВИКОРИСТАННЯ (USE CASE)")
    
    # Hide instructions placeholder text
    hide_placeholder_by_text(slide6, "На цьому та на наступних")
    
    usecase_png = DIAGRAMS_DIR / "use-case.png"
    if usecase_png.exists():
        w = Inches(7.5)
        h = Inches(4.3)
        left = (slide_w - w) / 2
        top = Inches(2.1)
        slide6.shapes.add_picture(str(usecase_png), left, top, w, h)
        print("  [+] Слайд 6: Вставлено Use Case діаграму")
    else:
        print("  [!] Слайд 6: use-case.png не знайдено")
        
    # ----------------------------------------------------
    # Slide 7: Class Diagram
    # ----------------------------------------------------
    slide7 = prs.slides[6]
    for shape in slide7.shapes:
        replace_text_in_shape(shape, "НАЗВА ДІАГР АМИ", "ДІАГРАМА КЛАСІВ ПРЕДМЕТНОЇ ОБЛАСТІ")
    hide_placeholder_by_text(slide7, "На цьому та на наступних")
    
    class_png = DIAGRAMS_DIR / "class-diagram.png"
    if class_png.exists():
        w = Inches(8.5)
        h = Inches(4.2)
        left = (slide_w - w) / 2
        top = Inches(2.2)
        slide7.shapes.add_picture(str(class_png), left, top, w, h)
        print("  [+] Слайд 7: Вставлено діаграму класів")
    else:
        print("  [!] Слайд 7: class-diagram.png не знайдено")
        
    # ----------------------------------------------------
    # Slide 8: Sequence / Activity Diagram
    # ----------------------------------------------------
    slide8 = prs.slides[7]
    for shape in slide8.shapes:
        replace_text_in_shape(shape, "НАЗВА ДІАГР АМИ", "ДІАГРАМА ПОСЛІДОВНОСТІ ТА ДІЯЛЬНОСТІ")
    hide_placeholder_by_text(slide8, "На цьому та на наступних")
    
    seq_png = DIAGRAMS_DIR / "sequence-automation.png"
    act_png = DIAGRAMS_DIR / "activity-simulation.png"
    
    if seq_png.exists() and act_png.exists():
        # Place side-by-side
        w = Inches(5.2)
        h = Inches(4.1)
        left1 = (slide_w - w * 2 - Inches(0.4)) / 2
        left2 = left1 + w + Inches(0.4)
        top = Inches(2.1)
        slide8.shapes.add_picture(str(seq_png), left1, top, w, h)
        slide8.shapes.add_picture(str(act_png), left2, top, w, h)
        print("  [+] Слайд 8: Вставлено діаграми послідовності та діяльності side-by-side")
    elif seq_png.exists():
        w = Inches(7.5)
        h = Inches(4.3)
        left = (slide_w - w) / 2
        top = Inches(2.1)
        slide8.shapes.add_picture(str(seq_png), left, top, w, h)
        print("  [+] Слайд 8: Вставлено діаграму послідовності")
    else:
        print("  [!] Слайд 8: діаграми не знайдено")
        
    # ----------------------------------------------------
    # Slide 9: Screenshots
    # ----------------------------------------------------
    slide9 = prs.slides[8]
    for shape in slide9.shapes:
        replace_text_in_shape(shape, "ЕКР АННІ ФОРМИ", "ІНТЕРФЕЙС ВЕБ-СИСТЕМИ SMARTHOME")
    hide_placeholder_by_text(slide9, "результат розробки")
    
    dash_png = SCREENSHOTS_DIR / "02-dashboard.png"
    rules_png = SCREENSHOTS_DIR / "05-admin-rules.png"
    
    if dash_png.exists() and rules_png.exists():
        w = Inches(5.8)
        h = Inches(3.6)
        left1 = (slide_w - w * 2 - Inches(0.4)) / 2
        left2 = left1 + w + Inches(0.4)
        top = Inches(2.2)
        slide9.shapes.add_picture(str(dash_png), left1, top, w, h)
        slide9.shapes.add_picture(str(rules_png), left2, top, w, h)
        print("  [+] Слайд 9: Вставлено два скріншоти side-by-side")
    elif dash_png.exists():
        w = Inches(8.5)
        h = Inches(4.5)
        left = (slide_w - w) / 2
        top = Inches(2.1)
        slide9.shapes.add_picture(str(dash_png), left, top, w, h)
        print("  [+] Слайд 9: Вставлено один скріншот")
    else:
        print("  [!] Слайд 9: Скріншоти не знайдено")
        
    # ----------------------------------------------------
    # Slide 10: Conclusions
    # ----------------------------------------------------
    slide10 = prs.slides[9]
    # Replace title just in case
    for shape in slide10.shapes:
        replace_text_in_shape(shape, "ВИСНОВКИ", "ВИСНОВКИ")
        
    conclusions_text = (
        "• Мети роботи досягнуто: створено працездатний веб-застосунок SmartHome.\n"
        "• Реалізовано об'єктно-орієнтовану ієрархію пристроїв та TPH-схему в EF Core.\n"
        "• Імплементовано фоновий сервіс симуляції кімнатної температури та охолодження.\n"
        "• Розроблено Rules Engine для автоматичного виконання правил користувача.\n"
        "• Створено повноцінне журналювання подій (ручних та автоматичних) з фільтрацією.\n"
        "• Контрольне тестування підтвердило стабільність роботи всіх модулів системи."
    )
    fill_body_placeholder(slide10, conclusions_text, font_size=16)
    print("  [+] Слайд 10 (Висновки) заповнено")
    
    # Save presentation
    prs.save(str(OUTPUT_PATH))
    print(f"\nПрезентацію успішно оновлено та збережено у: {OUTPUT_PATH.name} ({OUTPUT_PATH.stat().st_size} байт).")

if __name__ == "__main__":
    main()
