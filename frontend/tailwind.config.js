/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./src/**/*.{html,ts}",
  ],
  theme: {
    extend: {
      colors: {
        gray: {
          50: '#f8f9fa',
          100: '#f8f9fa',
          200: '#e9ecef',
          300: '#dee2e6',
          400: '#ced4da',
          500: '#adb5bd',
          600: '#6c757d',
          700: '#495057',
          800: '#343a40',
          900: '#212529',
        },
        primary: {
          DEFAULT: '#cb0c9f', // Soft UI Purple/Pink
          hover: '#830065',
        },
        secondary: {
          DEFAULT: '#8392ab',
        },
        success: {
          DEFAULT: '#82d616',
        },
        info: {
          DEFAULT: '#17c1e8',
        },
        warning: {
          DEFAULT: '#fbcf33',
        },
        danger: {
          DEFAULT: '#ea0606',
        },
        light: {
          DEFAULT: '#e9ecef',
        },
        dark: {
          DEFAULT: '#344767',
        }
      },
      fontFamily: {
        sans: ['Open Sans', 'sans-serif'],
      },
      boxShadow: {
        'soft-xs': '0 2px 9px -5px rgba(0, 0, 0, 0.07)',
        'soft-sm': '0 5px 10px -3px rgba(0, 0, 0, 0.05)',
        'soft-md': '0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06)',
        'soft-lg': '0 20px 27px 0 rgba(0, 0, 0, 0.05)',
        'soft-xl': '0 8px 26px -4px rgba(0, 0, 0, 0.15), 0 8px 9px -5px rgba(0, 0, 0, 0.06)',
      },
      borderRadius: {
        'xl': '1rem',
        '2xl': '1.5rem',
      }
    },
  },
  plugins: [],
}
