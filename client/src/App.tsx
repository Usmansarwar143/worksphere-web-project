import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import { Navbar } from './components/layout/Navbar';
import { Footer } from './components/layout/Footer';
import { LoginPage } from './pages/auth/LoginPage';
import { RegisterPage } from './pages/auth/RegisterPage';
import { ProtectedRoute } from './components/layout/ProtectedRoute';
import { CandidateDashboard } from './pages/candidate/CandidateDashboard';
import { RecruiterDashboard } from './pages/recruiter/RecruiterDashboard';
import { JobList } from './pages/jobs/JobList';
import { JobDetail } from './pages/jobs/JobDetail';
import { JobCreate } from './pages/jobs/JobCreate';
import { CandidateRankings } from './pages/recruiter/CandidateRankings';

const RootRedirect = () => {
  const { isAuthenticated, user, isLoading } = useAuth();
  
  if (isLoading) return null;
  
  if (!isAuthenticated || !user) {
    return <Navigate to="/login" replace />;
  }
  
  return <Navigate to={user.role === 'Recruiter' ? '/recruiter' : '/candidate'} replace />;
};

function AppRoutes() {
  return (
    <div className="min-h-screen relative overflow-hidden bg-background">
      {/* Dynamic Background Orbs for Glassmorphism Textures using the extracted palette */}
      <div className="absolute top-[-10%] left-[-10%] w-[500px] h-[500px] rounded-full bg-[#A4B5C4]/40 blur-[100px] pointer-events-none" />
      <div className="absolute bottom-[-10%] right-[-10%] w-[600px] h-[600px] rounded-full bg-[#E3C39D]/40 blur-[120px] pointer-events-none" />
      <div className="absolute top-[40%] left-[60%] w-[400px] h-[400px] rounded-full bg-[#A68868]/20 blur-[90px] pointer-events-none" />

      <div className="relative z-10 flex flex-col min-h-screen">
        <Navbar />
        <main className="flex-1">
          <Routes>
            <Route path="/" element={<RootRedirect />} />
            <Route path="/login" element={<LoginPage />} />
            <Route path="/register" element={<RegisterPage />} />
            
            {/* Candidate Routes */}
            <Route path="/candidate" element={
              <ProtectedRoute allowedRoles={['Candidate']}>
                <CandidateDashboard />
              </ProtectedRoute>
            } />
            
            <Route path="/jobs" element={
              <ProtectedRoute allowedRoles={['Candidate']}>
                <JobList />
              </ProtectedRoute>
            } />
            
            <Route path="/jobs/:id" element={
              <ProtectedRoute>
                <JobDetail />
              </ProtectedRoute>
            } />
            
            {/* Recruiter Routes */}
            <Route path="/recruiter" element={
              <ProtectedRoute allowedRoles={['Recruiter']}>
                <RecruiterDashboard />
              </ProtectedRoute>
            } />
            
            <Route path="/jobs/create" element={
              <ProtectedRoute allowedRoles={['Recruiter']}>
                <JobCreate />
              </ProtectedRoute>
            } />
            
            <Route path="/jobs/:jobId/candidates" element={
              <ProtectedRoute allowedRoles={['Recruiter']}>
                <CandidateRankings />
              </ProtectedRoute>
            } />

            {/* Fallback */}
            <Route path="*" element={<Navigate to="/" replace />} />
          </Routes>
        </main>
        <Footer />
      </div>
    </div>
  );
}

function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <AppRoutes />
      </BrowserRouter>
    </AuthProvider>
  );
}

export default App;
