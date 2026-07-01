import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import { Hexagon, LogOut, User as UserIcon } from 'lucide-react';

export const Navbar = () => {
    const { user, logout, isAuthenticated } = useAuth();
    const navigate = useNavigate();

    const handleLogout = () => {
        logout();
        navigate('/login');
    };

    return (
        <nav className="sticky top-0 z-50 w-full border-b border-border bg-surface/80 backdrop-blur-md">
            <div className="mx-auto flex h-16 max-w-7xl items-center justify-between px-4 sm:px-6 lg:px-8">
                <div className="flex items-center gap-2">
                    <Hexagon className="h-6 w-6 text-primary animate-pulse" />
                    <Link to="/" className="text-xl font-bold tracking-tight text-textMain hover:text-primary transition-colors">
                        Work<span className="text-primary">Sphere</span>
                    </Link>
                </div>

                <div className="flex items-center gap-4">
                    {isAuthenticated && user ? (
                        <>
                            <Link 
                                to={user.role === 'Recruiter' ? '/recruiter' : '/candidate'} 
                                className="text-sm font-medium text-textMuted hover:text-textMain transition-colors"
                            >
                                Dashboard
                            </Link>

                            {user.role === 'Candidate' && (
                                <Link to="/jobs" className="text-sm font-medium text-textMuted hover:text-textMain transition-colors">
                                    Browse Jobs
                                </Link>
                            )}

                            <div className="h-6 w-px bg-border mx-2"></div>

                            <div className="flex items-center gap-2 text-sm text-textMain bg-background border border-border px-3 py-1.5 rounded-full">
                                <UserIcon className="h-4 w-4 text-primary" />
                                <span className="font-medium">{user.fullName}</span>
                                <span className="text-xs bg-primary/20 text-primary px-2 py-0.5 rounded-full ml-1">
                                    {user.role}
                                </span>
                            </div>

                            <button 
                                onClick={handleLogout}
                                className="p-2 text-textMuted hover:text-danger hover:bg-danger/10 rounded-full transition-all"
                                title="Logout"
                            >
                                <LogOut className="h-5 w-5" />
                            </button>
                        </>
                    ) : (
                        <div className="flex gap-3">
                            <Link to="/login" className="text-sm font-medium text-textMuted hover:text-textMain px-3 py-2 transition-colors">
                                Sign In
                            </Link>
                            <Link to="/register" className="btn-primary text-sm px-4 py-2">
                                Get Started
                            </Link>
                        </div>
                    )}
                </div>
            </div>
        </nav>
    );
};
