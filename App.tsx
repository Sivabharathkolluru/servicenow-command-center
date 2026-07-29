import React, { useEffect } from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { ThemeProvider, CssBaseline } from '@mui/material';
import { QueryClientProvider } from '@tanstack/react-query';
import { Provider } from 'react-redux';
import { Toaster } from 'react-hot-toast';
import { useDispatch, useSelector } from 'react-redux';

import store from './store/store';
import { queryClient } from './services/queryClient';
import { useAuth } from './hooks/useAuth';
import { getTheme } from './theme/fluent-ui-theme';

// Components
import Navigation from './components/Shared/Navigation';
import ProtectedRoute from './components/Shared/ProtectedRoute';
import LoadingSpinner from './components/Shared/LoadingSpinner';

// Pages
import LoginPage from './pages/LoginPage';
import IncidentDashboard from './components/Dashboard/IncidentDashboard';
import SLAMonitoring from './components/Dashboard/SLAMonitoring';
import TeamPerformance from './components/Dashboard/TeamPerformance';
import ChangeCalendar from './components/Dashboard/ChangeCalendar';
import IncidentDetail from './components/Incident/IncidentDetail';
import AIAssistant from './components/AI/ChatAssistant';
import DailyReport from './components/Reports/DailyReport';
import NotFound from './pages/NotFound';

/**
 * Root App Component
 * Manages authentication, theme, and routing
 */
function AppContent() {
  const dispatch = useDispatch();
  const { isAuthenticated, loading, user } = useAuth();
  const isDarkMode = useSelector((state: any) => state.ui.darkMode);
  const theme = getTheme(isDarkMode);

  useEffect(() => {
    // Initialize app
    console.log('App initialized');
  }, []);

  if (loading) {
    return <LoadingSpinner fullScreen />;
  }

  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <div className="app-container">
        {isAuthenticated && <Navigation />}
        
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          
          <Route
            path="/dashboard"
            element={
              <ProtectedRoute>
                <IncidentDashboard />
              </ProtectedRoute>
            }
          />
          
          <Route
            path="/incidents/:id"
            element={
              <ProtectedRoute>
                <IncidentDetail />
              </ProtectedRoute>
            }
          />
          
          <Route
            path="/sla"
            element={
              <ProtectedRoute>
                <SLAMonitoring />
              </ProtectedRoute>
            }
          />
          
          <Route
            path="/team-performance"
            element={
              <ProtectedRoute requiredRole="manager">
                <TeamPerformance />
              </ProtectedRoute>
            }
          />
          
          <Route
            path="/changes"
            element={
              <ProtectedRoute>
                <ChangeCalendar />
              </ProtectedRoute>
            }
          />
          
          <Route
            path="/ai-assistant"
            element={
              <ProtectedRoute>
                <AIAssistant />
              </ProtectedRoute>
            }
          />
          
          <Route
            path="/reports"
            element={
              <ProtectedRoute>
                <DailyReport />
              </ProtectedRoute>
            }
          />
          
          <Route path="/" element={<Navigate to="/dashboard" replace />} />
          <Route path="*" element={<NotFound />} />
        </Routes>

        <Toaster
          position="top-right"
          reverseOrder={false}
          gutter={8}
          toastOptions={{
            duration: 4000,
            style: {
              background: isDarkMode ? '#2d2d2d' : '#fff',
              color: isDarkMode ? '#fff' : '#000',
            },
          }}
        />
      </div>
    </ThemeProvider>
  );
}

/**
 * Main App Component with all Providers
 */
export default function App() {
  return (
    <Provider store={store}>
      <QueryClientProvider client={queryClient}>
        <Router>
          <AppContent />
        </Router>
      </QueryClientProvider>
    </Provider>
  );
}
