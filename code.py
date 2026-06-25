import sys
import os
import subprocess
import ctypes
import tkinter as tk
from tkinter import messagebox
from tkinter import ttk
from PIL import Image, ImageTk

def is_admin():
    try:
        return ctypes.windll.shell32.IsUserAnAdmin()
    except:
        return False

def run_as_admin():
    if not is_admin():
        ctypes.windll.shell32.ShellExecuteW(None, "runas", sys.executable, " ".join(sys.argv), None, 1)
        sys.exit()

def kill_teamspeak():
    try:
        processes = ['ts3client_win64.exe', 'ts3client_win32.exe', 'TeamSpeak3.exe']
        for proc in processes:
            subprocess.run(['taskkill', '/f', '/im', proc], capture_output=True)
    except Exception as e:
        print(f"Error killing TeamSpeak: {e}")

def add_to_hosts():
    hosts_path = r"C:\Windows\System32\drivers\etc\hosts"
    lines_to_add = [
        "127.0.0.1 blacklist.teamspeak.com",
        "127.0.0.1 blacklist2.teamspeak.com"
    ]

    try:
        with open(hosts_path, 'r', encoding='utf-8') as f:
            content = f.read()

        already_exists = all(line in content for line in lines_to_add)
        if already_exists:
            messagebox.showinfo("Information", "✅ These lines already exist in the hosts file!", icon='info')
            return

        with open(hosts_path, 'a', encoding='utf-8') as f:
            f.write("\n# Added by TeamSpeak Unblocker\n")
            for line in lines_to_add:
                f.write(line + "\n")

        messagebox.showinfo("Success", "🎉 Lines successfully added to the hosts file!\n\nYour TeamSpeak should now work without issues.", icon='info')
    except Exception as e:
        messagebox.showerror("Error", f"Error writing to hosts file:\n{str(e)}\n\nMake sure to run the program with Run as Administrator.", icon='error')

def on_unblock_click():
    kill_teamspeak()
    add_to_hosts()

def on_enter(e):
    e.widget['background'] = '#219a52'

def on_leave(e):
    e.widget['background'] = '#2ecc71'

def set_window_icon(root, icon_filename="logo.png"):
    """Set window icon using PNG and resize to 64x64"""
    try:
        if getattr(sys, 'frozen', False) and hasattr(sys, '_MEIPASS'):
            base_path = sys._MEIPASS
        else:
            base_path = os.path.dirname(os.path.abspath(__file__))
        
        icon_path = os.path.join(base_path, icon_filename)
        if not os.path.exists(icon_path):
            print(f"Icon file not found: {icon_path}")
            return None
        
        icon_image = Image.open(icon_path)
        icon_image = icon_image.resize((64, 64), Image.Resampling.LANCZOS)
        photo_icon = ImageTk.PhotoImage(icon_image)
        
        root.wm_iconbitmap() 
        root.iconphoto(True, photo_icon)
        
        return photo_icon 
    except Exception as e:
        print(f"Error loading icon: {str(e)}")
        return None

def set_window_icon_ico(root, icon_filename="logo.ico"):
    """Set icon with ICO file (doesn't require PIL)"""
    try:
        if getattr(sys, 'frozen', False) and hasattr(sys, '_MEIPASS'):
            base_path = sys._MEIPASS
        else:
            base_path = os.path.dirname(os.path.abspath(__file__))
        
        icon_path = os.path.join(base_path, icon_filename)
        if os.path.exists(icon_path):
            root.iconbitmap(icon_path)
            return True
    except Exception as e:
        print(f"Error loading icon: {str(e)}")
    return False

def create_ui():
    root = tk.Tk()
    root.title("TeamSpeak Blacklist Remover")
    root.geometry("520x420")
    root.resizable(False, False)
    
    app_icon = set_window_icon(root, "logo.png")  
    if app_icon:
        root._app_icon = app_icon  
    
    
    root.configure(bg='#1a1a2e')
    
    main_frame = tk.Frame(root, bg='#16213e')
    main_frame.pack(fill='both', expand=True, padx=2, pady=2)
    
    header_frame = tk.Frame(main_frame, bg='#0f3460')
    header_frame.pack(fill='x', pady=0)
    
    try:
        if getattr(sys, 'frozen', False) and hasattr(sys, '_MEIPASS'):
            base_path = sys._MEIPASS
        else:
            base_path = os.path.dirname(os.path.abspath(__file__))
        
        logo_path = os.path.join(base_path, "logo.png")
        if os.path.exists(logo_path):
            logo_img = Image.open(logo_path)
            logo_img = logo_img.resize((40, 40), Image.Resampling.LANCZOS)
            logo_photo = ImageTk.PhotoImage(logo_img)
            
            logo_label = tk.Label(header_frame, image=logo_photo, bg='#0f3460')
            logo_label.image = logo_photo  # Prevent garbage collection
            logo_label.pack(side='left', padx=15, pady=10)
    except Exception as e:
        print(f"Could not load logo in header: {e}")
    
    header_label = tk.Label(
        header_frame,
        text="🎮 TeamSpeak Unblocker",
        font=("Segoe UI", 22, "bold"),
        bg='#0f3460',
        fg='#e94560'
    )
    header_label.pack(pady=20)
    
    separator = ttk.Separator(main_frame, orient='horizontal')
    separator.pack(fill='x', padx=40, pady=5)
    
    desc_frame = tk.Frame(main_frame, bg='#16213e')
    desc_frame.pack(pady=20)
    
    desc_text = """This tool helps you bypass TeamSpeak's 
    blacklist restrictions.
    
    With one click, your HOSTS file will be updated
    and your TeamSpeak will work freely."""
    
    desc_label = tk.Label(
        desc_frame,
        text=desc_text,
        font=("Segoe UI", 10),
        bg='#16213e',
        fg='#a8a8b3',
        justify='center'
    )
    desc_label.pack()
    
    button_frame = tk.Frame(main_frame, bg='#16213e')
    button_frame.pack(pady=30)
    
    unblock_btn = tk.Button(
        button_frame,
        text="🔓  Remove Blacklist  🔓",
        command=on_unblock_click,
        font=("Segoe UI", 13, "bold"),
        bg='#2ecc71',
        fg='white',
        activebackground='#27ae60',
        activeforeground='white',
        bd=0,
        padx=40,
        pady=12,
        cursor="hand2",
        relief='flat'
    )
    unblock_btn.pack()
    
    unblock_btn.bind("<Enter>", on_enter)
    unblock_btn.bind("<Leave>", on_leave)
    
    info_frame = tk.Frame(main_frame, bg='#16213e')
    info_frame.pack(pady=10)
    
    status_text = "🟢 Ready"
    if not is_admin():
        status_text = "🔴 No admin access!"
    
    status_label = tk.Label(
        info_frame,
        text=status_text,
        font=("Segoe UI", 9),
        bg='#16213e',
        fg='#e94560' if not is_admin() else '#2ecc71'
    )
    status_label.pack()
    
    footer_frame = tk.Frame(main_frame, bg='#0f3460')
    footer_frame.pack(side='bottom', fill='x')
    
    footer_label = tk.Label(
        footer_frame,
        text="⚠️  Make sure to Run as Administrator  ⚠️",
        font=("Segoe UI", 9, "bold"),
        bg='#0f3460',
        fg='#ffd700' if not is_admin() else '#ffd700'
    )
    footer_label.pack(pady=10)
    
    if not is_admin():
        messagebox.showwarning(
            "Admin Access Required",
            "For proper functionality, please run the program with\nRun as Administrator.",
            icon='warning'
        )
        footer_label.config(fg='#ff4444')
    
    root.mainloop()

if __name__ == "__main__":
    if sys.platform == "win32":
        run_as_admin()
        create_ui()
    else:
        print("This program only works on Windows.")
        sys.exit(1)