/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        background: '#CDD5DB', 
        surface: '#CDD5DB',    
        primary: '#605BE3',    
        primaryHover: '#4B47B8',
        accent: '#E3C39D',     
        textMain: '#071739',   
        textMuted: '#4B6382',  
        border: '#A4B5C4',     
        success: '#10b981',
        warning: '#f59e0b',
        danger: '#ef4444'
      },
      fontFamily: {
        sans: ['Inter', 'sans-serif'],
      }
    },
  },
  plugins: [],
}
