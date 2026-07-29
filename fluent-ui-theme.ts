import { createTheme, ThemeOptions } from '@mui/material/styles';

/**
 * Fluent UI Color Palette - Windows 11 Inspired
 * 
 * Design System:
 * - Primary: Modern Blue (Fluent Standard)
 * - Accent: Alert Red (Critical incidents)
 * - Success: Green (Resolved, SLA met)
 * - Warning: Orange (Warnings, near breach)
 * - Info: Cyan (Informational)
 * - Neutral: Grays (Fluent standard palette)
 */

const fluentPalette = {
  // Windows 11 Standard Colors
  primary: '#0078D4', // Fluent Blue
  secondary: '#50E6FF', // Fluent Cyan
  error: '#C50F1F', // Fluent Red
  warning: '#FFB900', // Fluent Orange
  success: '#17B890', // Fluent Green
  info: '#00BCF2', // Fluent Light Blue
  
  // Neutral Palette
  white: '#FFFFFF',
  neutral10: '#FAF9F8', // Light backgrounds
  neutral20: '#F3F2F1',
  neutral40: '#E1DFDD',
  neutral50: '#D2D0CE',
  neutral60: '#C8C6C4',
  neutral70: '#BEBBB8',
  neutral80: '#8A8886',
  neutral90: '#5E5E5E',
  neutral100: '#404040',
  neutral110: '#2B2B2B', // Dark backgrounds
  black: '#000000',
};

/**
 * Light Theme - Professional Enterprise
 */
const lightThemeOptions: ThemeOptions = {
  palette: {
    mode: 'light',
    primary: {
      main: fluentPalette.primary,
      light: '#40A9FF',
      dark: '#005A9E',
      contrastText: '#FFFFFF',
    },
    secondary: {
      main: fluentPalette.secondary,
      light: '#67EBFF',
      dark: '#38B7D1',
      contrastText: '#FFFFFF',
    },
    error: {
      main: fluentPalette.error,
      light: '#F3D9DB',
      dark: '#A4373A',
      contrastText: '#FFFFFF',
    },
    warning: {
      main: fluentPalette.warning,
      light: '#FFE8A8',
      dark: '#DC8C03',
      contrastText: '#000000',
    },
    success: {
      main: fluentPalette.success,
      light: '#A7EEE8',
      dark: '#0F6E5F',
      contrastText: '#FFFFFF',
    },
    info: {
      main: fluentPalette.info,
      light: '#99E8F5',
      dark: '#005A6F',
      contrastText: '#FFFFFF',
    },
    background: {
      default: fluentPalette.neutral10,
      paper: fluentPalette.white,
    },
    text: {
      primary: fluentPalette.neutral110,
      secondary: fluentPalette.neutral80,
      disabled: fluentPalette.neutral60,
    },
    divider: fluentPalette.neutral40,
  },
  typography: {
    fontFamily: "'Segoe UI', 'Helvetica Neue', sans-serif",
    fontSize: 14,
    fontWeightLight: 300,
    fontWeightRegular: 400,
    fontWeightMedium: 500,
    fontWeightBold: 700,
    h1: {
      fontSize: '32px',
      fontWeight: 600,
      lineHeight: '40px',
      letterSpacing: '-0.5px',
    },
    h2: {
      fontSize: '28px',
      fontWeight: 600,
      lineHeight: '36px',
    },
    h3: {
      fontSize: '24px',
      fontWeight: 600,
      lineHeight: '32px',
    },
    h4: {
      fontSize: '20px',
      fontWeight: 600,
      lineHeight: '28px',
    },
    h5: {
      fontSize: '16px',
      fontWeight: 600,
      lineHeight: '24px',
    },
    h6: {
      fontSize: '14px',
      fontWeight: 600,
      lineHeight: '20px',
    },
    body1: {
      fontSize: '14px',
      fontWeight: 400,
      lineHeight: '20px',
    },
    body2: {
      fontSize: '12px',
      fontWeight: 400,
      lineHeight: '16px',
    },
    caption: {
      fontSize: '12px',
      fontWeight: 500,
      lineHeight: '16px',
      color: fluentPalette.neutral80,
    },
  },
  shape: {
    borderRadius: 8, // Fluent standard
  },
  components: {
    MuiButton: {
      styleOverrides: {
        root: {
          textTransform: 'none',
          fontWeight: 500,
          fontSize: '14px',
          padding: '8px 16px',
          borderRadius: '8px',
          transition: 'all 0.2s ease-in-out',
        },
        contained: {
          boxShadow: 'none',
          '&:hover': {
            boxShadow: '0 4px 8px rgba(0, 0, 0, 0.1)',
          },
        },
      },
    },
    MuiCard: {
      styleOverrides: {
        root: {
          borderRadius: '12px',
          boxShadow: '0 1px 4px rgba(0, 0, 0, 0.08)',
          backgroundColor: fluentPalette.white,
          border: `1px solid ${fluentPalette.neutral40}`,
          backdropFilter: 'blur(10px)',
          backgroundColor: 'rgba(255, 255, 255, 0.85)',
        },
      },
    },
    MuiPaper: {
      styleOverrides: {
        root: {
          borderRadius: '8px',
          boxShadow: '0 1px 4px rgba(0, 0, 0, 0.08)',
        },
      },
    },
    MuiTextField: {
      styleOverrides: {
        root: {
          '& .MuiOutlinedInput-root': {
            borderRadius: '8px',
            backgroundColor: fluentPalette.white,
            '&:hover fieldset': {
              borderColor: fluentPalette.primary,
            },
          },
        },
      },
    },
    MuiChip: {
      styleOverrides: {
        root: {
          borderRadius: '6px',
          fontWeight: 500,
        },
      },
    },
    MuiAppBar: {
      styleOverrides: {
        root: {
          boxShadow: '0 1px 4px rgba(0, 0, 0, 0.08)',
          borderBottom: `1px solid ${fluentPalette.neutral40}`,
          backgroundColor: fluentPalette.white,
        },
      },
    },
    MuiDrawer: {
      styleOverrides: {
        paper: {
          borderRight: `1px solid ${fluentPalette.neutral40}`,
          backgroundColor: fluentPalette.white,
        },
      },
    },
  },
};

/**
 * Dark Theme - OLED Optimized
 */
const darkThemeOptions: ThemeOptions = {
  palette: {
    mode: 'dark',
    primary: {
      main: '#40A9FF',
      light: '#69C0FF',
      dark: '#0078D4',
      contrastText: '#000000',
    },
    secondary: {
      main: '#67EBFF',
      light: '#85F3FF',
      dark: '#38B7D1',
      contrastText: '#000000',
    },
    error: {
      main: '#FF6B6B',
      light: '#FF8C8C',
      dark: '#C50F1F',
      contrastText: '#000000',
    },
    warning: {
      main: '#FFD666',
      light: '#FFE58F',
      dark: '#FFB900',
      contrastText: '#000000',
    },
    success: {
      main: '#52C41A',
      light: '#95DE64',
      dark: '#17B890',
      contrastText: '#000000',
    },
    info: {
      main: '#00BCF2',
      light: '#00D9FF',
      dark: '#0078D4',
      contrastText: '#000000',
    },
    background: {
      default: '#1A1A1A', // OLED dark
      paper: '#2D2D2D',
    },
    text: {
      primary: '#FFFFFF',
      secondary: '#D0D0D0',
      disabled: '#808080',
    },
    divider: '#404040',
  },
  typography: {
    fontFamily: "'Segoe UI', 'Helvetica Neue', sans-serif",
    fontSize: 14,
    h1: {
      fontSize: '32px',
      fontWeight: 600,
      lineHeight: '40px',
    },
    h2: {
      fontSize: '28px',
      fontWeight: 600,
      lineHeight: '36px',
    },
    h3: {
      fontSize: '24px',
      fontWeight: 600,
      lineHeight: '32px',
    },
    h4: {
      fontSize: '20px',
      fontWeight: 600,
      lineHeight: '28px',
    },
    h5: {
      fontSize: '16px',
      fontWeight: 600,
      lineHeight: '24px',
    },
    h6: {
      fontSize: '14px',
      fontWeight: 600,
      lineHeight: '20px',
    },
    body1: {
      fontSize: '14px',
      fontWeight: 400,
      lineHeight: '20px',
    },
    body2: {
      fontSize: '12px',
      fontWeight: 400,
      lineHeight: '16px',
    },
  },
  shape: {
    borderRadius: 8,
  },
  components: {
    MuiButton: {
      styleOverrides: {
        root: {
          textTransform: 'none',
          fontWeight: 500,
          fontSize: '14px',
          borderRadius: '8px',
          transition: 'all 0.2s ease-in-out',
        },
      },
    },
    MuiCard: {
      styleOverrides: {
        root: {
          borderRadius: '12px',
          backgroundColor: '#2D2D2D',
          border: '1px solid #404040',
          backdropFilter: 'blur(10px)',
          backgroundColor: 'rgba(45, 45, 45, 0.6)',
        },
      },
    },
    MuiPaper: {
      styleOverrides: {
        root: {
          borderRadius: '8px',
          backgroundColor: '#2D2D2D',
          boxShadow: '0 1px 4px rgba(0, 0, 0, 0.3)',
        },
      },
    },
    MuiAppBar: {
      styleOverrides: {
        root: {
          backgroundColor: '#2D2D2D',
          borderBottom: '1px solid #404040',
        },
      },
    },
    MuiDrawer: {
      styleOverrides: {
        paper: {
          backgroundColor: '#2D2D2D',
          borderRight: '1px solid #404040',
        },
      },
    },
  },
};

/**
 * Factory function to get theme based on dark mode setting
 */
export const getTheme = (isDarkMode: boolean) => {
  return createTheme(isDarkMode ? darkThemeOptions : lightThemeOptions);
};

export const fluentColors = fluentPalette;
