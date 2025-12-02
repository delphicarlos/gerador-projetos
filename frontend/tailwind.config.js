/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./src/**/*.{html,ts}",
  ],
  theme: {
    extend: {
      colors: {
        primary: {
          DEFAULT: '#6c98e1',
          light: '#96b6ea',
          dark: '#427ad8',
        },
        neutral: {
          light: '#e6e6e6',
        },
        accent: {
          light: '#c1d3f2',
        }
      }
    },
  },
  plugins: [],
}
