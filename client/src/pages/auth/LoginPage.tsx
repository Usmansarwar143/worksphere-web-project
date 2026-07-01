import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { motion } from 'framer-motion';
import { LogIn, Loader2, Mail, Lock } from 'lucide-react';
import { useAuth } from '../../context/AuthContext';

export const LoginPage = () => {
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState('');
    const [isSubmitting, setIsSubmitting] = useState(false);
    
    const { login } = useAuth();
    const navigate = useNavigate();

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');
        setIsSubmitting(true);

        try {
            await login({ email, password });
            // Redirection logic can be handled in a Layout/App level based on auth state, 
            // but we'll force a redirect here for immediate feedback
            navigate('/');
        } catch (err: any) {
            if (err.response?.data?.errors) {
                const firstError = Object.values(err.response.data.errors)[0] as string[];
                setError(firstError[0]);
            } else {
                setError(err.response?.data?.message || err.response?.data?.title || 'Invalid email or password. Please check if the backend is running.');
            }
        } finally {
            setIsSubmitting(false);
        }
    };

    const handleDemoLogin = async (demoEmail: string, demoPass: string) => {
        setEmail(demoEmail);
        setPassword(demoPass);
        setError('');
        setIsSubmitting(true);

        try {
            await login({ email: demoEmail, password: demoPass });
            navigate('/');
        } catch (err: any) {
            if (err.response?.data?.errors) {
                const firstError = Object.values(err.response.data.errors)[0] as string[];
                setError(firstError[0]);
            } else {
                setError(err.response?.data?.message || err.response?.data?.title || 'Invalid email or password. Please check if the backend is running.');
            }
        } finally {
            setIsSubmitting(false);
        }
    };

    return (
        <div className="flex min-h-[calc(100vh-4rem)] items-center justify-center p-4">
            <motion.div 
                initial={{ opacity: 0, y: 20 }}
                animate={{ opacity: 1, y: 0 }}
                transition={{ duration: 0.5 }}
                className="w-full max-w-md"
            >
                <div className="glass-panel p-8">
                    <div className="text-center mb-8">
                        <div className="inline-flex items-center justify-center h-12 w-12 rounded-full bg-primary/10 text-primary mb-4">
                            <LogIn className="h-6 w-6" />
                        </div>
                        <h2 className="text-2xl font-bold text-textMain mb-2">Welcome Back</h2>
                        <p className="text-textMuted text-sm">Sign in to access your WorkSphere dashboard</p>
                    </div>

                    {error && (
                        <div className="mb-6 p-3 bg-danger/10 border border-danger/20 rounded-lg text-danger text-sm text-center">
                            {error}
                        </div>
                    )}

                    <form onSubmit={handleSubmit} className="space-y-5">
                        <div>
                            <label className="block text-sm font-medium text-textMuted mb-1">Email Address</label>
                            <div className="relative">
                                <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                                    <Mail className="h-5 w-5 text-textMuted" />
                                </div>
                                <input
                                    type="email"
                                    required
                                    value={email}
                                    onChange={(e) => setEmail(e.target.value)}
                                    className="input-field pl-10"
                                    placeholder="Enter your email"
                                />
                            </div>
                        </div>

                        <div>
                            <label className="block text-sm font-medium text-textMuted mb-1">Password</label>
                            <div className="relative">
                                <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                                    <Lock className="h-5 w-5 text-textMuted" />
                                </div>
                                <input
                                    type="password"
                                    required
                                    value={password}
                                    onChange={(e) => setPassword(e.target.value)}
                                    className="input-field pl-10"
                                    placeholder="Enter your password"
                                />
                            </div>
                        </div>

                        <button 
                            type="submit" 
                            disabled={isSubmitting}
                            className="btn-primary w-full flex justify-center items-center py-2.5 mt-2"
                        >
                            {isSubmitting ? (
                                <><Loader2 className="animate-spin -ml-1 mr-2 h-5 w-5" /> Signing in...</>
                            ) : 'Sign In'}
                        </button>
                    </form>

                    <div className="mt-8 text-center text-sm text-textMuted">
                        Don't have an account?{' '}
                        <Link to="/register" className="font-medium text-primary hover:text-primaryHover transition-colors">
                            Create one now
                        </Link>
                    </div>

                    {/* Demo Accounts Helper */}
                    <div className="mt-6 pt-6 border-t border-border">
                        <p className="text-xs text-textMuted mb-3 text-center uppercase tracking-wider font-semibold">Demo Accounts</p>
                        <div className="grid grid-cols-2 gap-3">
                            <button 
                                type="button"
                                onClick={() => handleDemoLogin('recruiter@demo.com', 'Password123!')}
                                className="text-xs bg-background border border-border rounded p-2 text-left hover:border-primary transition-colors"
                            >
                                <span className="block text-textMain font-medium">Recruiter</span>
                                <span className="block text-textMuted truncate">recruiter@demo.com</span>
                            </button>
                            <button 
                                type="button"
                                onClick={() => handleDemoLogin('candidate@demo.com', 'Password123!')}
                                className="text-xs bg-background border border-border rounded p-2 text-left hover:border-primary transition-colors"
                            >
                                <span className="block text-textMain font-medium">Candidate</span>
                                <span className="block text-textMuted truncate">candidate@demo.com</span>
                            </button>
                        </div>
                    </div>
                </div>
            </motion.div>
        </div>
    );
};
