import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ThemeService {
  private isDark = false;

  constructor() {
    this.loadTheme();
  }

  private loadTheme() {
    const storedTheme = localStorage.getItem('pos_theme');

    if (storedTheme === 'dark') {
      this.isDark = true;
      document.documentElement.classList.add('dark');
    } else {
      this.isDark = false;
      document.documentElement.classList.remove('dark');

      if(!storedTheme) {
        localStorage.setItem('pos_theme', 'light');
      }

    }
  }

  toggleTheme() {
    this.isDark = !this.isDark;

    if (this.isDark) {
      document.documentElement.classList.add('dark');
      localStorage.setItem('pos_theme', 'dark');
    } else {
      document.documentElement.classList.remove('dark');
      localStorage.setItem('pos_theme', 'light');
    }
  }

  get isDarkMode() {
    return this.isDark;
  }
}
