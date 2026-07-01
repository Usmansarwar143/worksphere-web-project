import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { motion } from 'framer-motion';
import { UserPlus, Loader2, User, Mail, Lock, Briefcase, Award } from 'lucide-react';
import { useAuth } from '../../context/AuthContext';

export const RegisterPage = () => {
    const [formData, setFormData] = useState({
        fullName: '',
        email: '',
        password: '',
        role: 'Candidate',
        experienceLevel: 'Entry'
    });
    const [error, setError] = useState('');
    const [isSubmitting, setIsSubmitting] = useState(false);
    
    const { register } = useAuth();
    const navigate = useNavigate();

    const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
        setFormData({
            ...formData,
            [e.target.name]: e.target.value
        });
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');
        setIsSubmitting(true);

        try {
            await register(formData);
            navigate('/');
        } catch (err: any) {
            if (err.response?.data?.errors) {
                const firstError = Object.values(err.response.data.errors)[0] as string[];
                setError(firstError[0]);
            } else {
                setError(err.response?.data?.message || err.response?.data?.title || 'Failed to register. Please check if the backend is running and try again.');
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
                        <div className="inline-flex items-center justify-center h-12 w-12 rounded-full bg-accent/10 text-accent mb-4">
                            <UserPlus className="h-6 w-6" />
                        </div>
                        <h2 className="text-2xl font-bold text-textMain mb-2">Create Account</h2>
                        <p className="text-textMuted text-sm">Join WorkSphere and supercharge your hiring or career</p>
                    </div>

                    {error && (
                        <div className="mb-6 p-3 bg-danger/10 border border-danger/20 rounded-lg text-danger text-sm text-center">
                            {error}
                        </div>
                    )}

                    <form onSubmit={handleSubmit} className="space-y-4">
                        <div>
                            <label className="block text-sm font-medium text-textMuted mb-1">Full Name</label>
                            <div className="relative">
                                <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                                    <User className="h-5 w-5 text-textMuted" />
                                </div>
                                <input
                                    type="text"
                                    name="fullName"
                                    required
                                    value={formData.fullName}
                                    onChange={handleChange}
                                    className="input-field pl-10"
                                    placeholder="John Doe"
                                />
                            </div>
                        </div>

                        <div>
                            <label className="block text-sm font-medium text-textMuted mb-1">Email Address</label>
                            <div className="relative">
                                <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                                    <Mail className="h-5 w-5 text-textMuted" />
                                </div>
                                <input
                                    type="email"
                                    name="email"
                                    required
                                    value={formData.email}
                                    onChange={handleChange}
                                    className="input-field pl-10"
                                    placeholder="john@example.com"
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
                                    name="password"
                                    required
                                    minLength={6}
                                    value={formData.password}
                                    onChange={handleChange}
                                    className="input-field pl-10"
                                    placeholder="Minimum 6 characters"
                                />
                            </div>
                        </div>

                        <div className="grid grid-cols-2 gap-4">
                            <div>
                                <label className="block text-sm font-medium text-textMuted mb-1">I am a...</label>
                                <div className="relative">
                                    <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                                        <Briefcase className="h-5 w-5 text-textMuted" />
                                    </div>
                                    <select
                                        name="role"
                                        value={formData.role}
                                        onChange={handleChange}
                                        className="input-field pl-10 appearance-none bg-background text-textMain"
                                    >
                                        <option value="Candidate">Candidate</option>
                                        <option value="Recruiter">Recruiter</option>
                                    </select>
                                </div>
                            </div>
                            
                            {formData.role === 'Candidate' && (
                                <div>
                                    <label className="block text-sm font-medium text-textMuted mb-1">Experience Level</label>
                                    <div className="relative">
                                        <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                                            <Award className="h-5 w-5 text-textMuted" />
                                        </div>
                                        <select
                                            name="experienceLevel"
                                            value={formData.experienceLevel}
                                            onChange={handleChange}
                                            className="input-field pl-10 appearance-none bg-background text-textMain"
                                        >
                                            <option value="Entry">Entry Level</option>
                                            <option value="Junior">Junior</option>
                                            <option value="Mid">Mid Level</option>
                                            <option value="Senior">Senior</option>
                                            <option value="Lead">Lead Level</option>
                                        </select>
                                    </div>
                                </div>
                            )}
                        </div>

                        <button 
                            type="submit" 
                            disabled={isSubmitting}
                            className="bg-accent text-textMain w-full flex justify-center items-center py-2.5 mt-4 rounded-lg font-medium transition-colors hover:bg-accent/80 disabled:opacity-50 disabled:cursor-not-allowed"
                        >
                            {isSubmitting ? (
                                <><Loader2 className="animate-spin -ml-1 mr-2 h-5 w-5" /> Creating account...</>
                            ) : 'Create Account'}
                        </button>
                    </form>

                    <div className="mt-8 text-center text-sm text-textMuted">
                        Already have an account?{' '}
                        <Link to="/login" className="font-medium text-textMain hover:text-accent transition-colors">
                            Sign in instead
                        </Link>
                    </div>
                </div>
            </motion.div>
        </div>
    );
};
