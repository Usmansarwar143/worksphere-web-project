import { useState, useEffect } from 'react';
import { useParams, useNavigate, Link } from 'react-router-dom';
import api from '../../services/api';
import type { Job } from '../../types';
import { 
    MapPin, 
    Briefcase, 
    Calendar, 
    CheckCircle2, 
    AlertCircle, 
    Loader2, 
    ChevronLeft, 
    Send,
    BarChart
} from 'lucide-react';
import { useAuth } from '../../context/AuthContext';
import { motion, AnimatePresence } from 'framer-motion';

export const JobDetail = () => {
    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();
    const { user } = useAuth();
    
    const [job, setJob] = useState<Job | null>(null);
    const [isLoading, setIsLoading] = useState(true);
    const [isApplying, setIsApplying] = useState(false);
    const [applicationStatus, setApplicationStatus] = useState<'none' | 'success' | 'error'>('none');
    const [errorMessage, setErrorMessage] = useState('');

    useEffect(() => {
        const fetchJob = async () => {
            try {
                const response = await api.get<Job>(`/jobs/${id}`);
                setJob(response.data);
            } catch (error) {
                console.error('Failed to fetch job details', error);
                setErrorMessage('Job not found or no longer available.');
                setApplicationStatus('error');
            } finally {
                setIsLoading(false);
            }
        };

        fetchJob();
    }, [id]);

    const handleApply = async () => {
        if (!user) {
            navigate('/login');
            return;
        }

        if (!user.hasResume) {
            setErrorMessage('Please upload your resume in the dashboard before applying.');
            setApplicationStatus('error');
            return;
        }

        setIsApplying(true);
        setApplicationStatus('none');

        try {
            await api.post('/applications/apply', { jobId: id });
            setApplicationStatus('success');
        } catch (error: any) {
            setErrorMessage(error.response?.data?.message || 'Failed to submit application. You might have already applied.');
            setApplicationStatus('error');
        } finally {
            setIsApplying(false);
        }
    };

    if (isLoading) {
        return (
            <div className="flex h-[calc(100vh-4rem)] items-center justify-center">
                <Loader2 className="h-8 w-8 animate-spin text-primary" />
            </div>
        );
    }

    if (!job) {
        return (
            <div className="max-w-xl mx-auto mt-20 text-center">
                <div className="p-8 glass-panel">
                    <AlertCircle className="h-12 w-12 text-danger mx-auto mb-4" />
                    <h2 className="text-2xl font-bold text-textMain mb-2">Error</h2>
                    <p className="text-textMuted mb-6">{errorMessage}</p>
                    <Link to="/jobs" className="btn-primary inline-flex items-center gap-2">
                        <ChevronLeft className="h-4 w-4" /> Back to Jobs
                    </Link>
                </div>
            </div>
        );
    }

    return (
        <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-10">
            <Link to="/jobs" className="inline-flex items-center gap-2 text-textMuted hover:text-textMain transition-colors mb-8">
                <ChevronLeft className="h-4 w-4" /> Back to Results
            </Link>

            <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
                {/* Main Content */}
                <div className="lg:col-span-2 space-y-8">
                    <div className="bg-surface/50 border border-border rounded-2xl p-8">
                        <div className="flex justify-between items-start mb-6">
                            <div>
                                <h1 className="text-3xl font-bold text-textMain mb-2">{job.title}</h1>
                                <p className="text-primary font-medium">{job.recruiter.fullName} • Recruitment Team</p>
                            </div>
                            {!job.isActive && (
                                <span className="px-3 py-1 bg-danger/10 text-danger border border-danger/20 rounded-full text-xs font-bold uppercase tracking-wider">
                                    Closed
                                </span>
                            )}
                        </div>

                        <div className="flex flex-wrap gap-6 mb-8 py-4 border-y border-border/50">
                            <div className="flex items-center gap-2 text-textMuted">
                                <MapPin className="h-5 w-5 text-primary" />
                                <span>{job.location}</span>
                            </div>
                            <div className="flex items-center gap-2 text-textMuted">
                                <Briefcase className="h-5 w-5 text-primary" />
                                <span>{job.experienceLevel}</span>
                            </div>
                            <div className="flex items-center gap-2 text-textMuted">
                                <Calendar className="h-5 w-5 text-primary" />
                                <span>Posted {new Date(job.createdAt).toLocaleDateString()}</span>
                            </div>
                        </div>

                        <div className="prose prose-invert max-w-none">
                            <h2 className="text-xl font-bold text-textMain mb-4">Job Description</h2>
                            <p className="text-textMuted leading-relaxed whitespace-pre-line">
                                {job.description}
                            </p>
                        </div>
                    </div>

                    <div className="card">
                        <h2 className="text-xl font-bold text-textMain mb-6 flex items-center gap-2">
                            <BarChart className="h-5 w-5 text-accent" />
                            Required Skills & Scoring Weight
                        </h2>
                        <div className="space-y-4">
                            {job.requiredSkills.sort((a, b) => b.weight - a.weight).map((skill) => (
                                <div key={skill.skillId} className="flex items-center justify-between p-3 bg-background border border-border rounded-xl">
                                    <div className="flex items-center gap-3">
                                        <div className="h-2 w-2 rounded-full bg-primary shadow-[0_0_8px_rgba(59,130,246,0.5)]"></div>
                                        <div>
                                            <span className="text-textMain font-medium">{skill.skillName}</span>
                                            <span className="text-xs text-textMuted block">{skill.category}</span>
                                        </div>
                                    </div>
                                    <div className="flex items-center gap-4">
                                        <div className="text-right">
                                            <div className="text-[10px] text-textMuted uppercase font-bold">Weighting</div>
                                            <div className="text-sm font-bold text-primary">Priority {skill.weight}/5</div>
                                        </div>
                                        {skill.isRequired && (
                                            <span className="px-2 py-0.5 bg-primary/10 text-primary border border-primary/20 rounded text-[10px] font-bold uppercase">
                                                Required
                                            </span>
                                        )}
                                    </div>
                                </div>
                            ))}
                        </div>
                    </div>
                </div>

                {/* Sidebar - Actions */}
                <div className="space-y-6">
                    <div className="card sticky top-24">
                        <h3 className="text-lg font-bold text-textMain mb-6 underline decoration-primary underline-offset-8 decoration-2">
                            Apply for this Position
                        </h3>

                        <AnimatePresence mode="wait">
                            {applicationStatus === 'success' ? (
                                <motion.div 
                                    initial={{ opacity: 0, scale: 0.9 }}
                                    animate={{ opacity: 1, scale: 1 }}
                                    className="p-6 text-center"
                                >
                                    <CheckCircle2 className="h-12 w-12 text-success mx-auto mb-4" />
                                    <h4 className="text-lg font-bold text-textMain mb-2">Application Sent!</h4>
                                    <p className="text-sm text-textMuted mb-6">
                                        Your profile is now being reviewed by the automated matching engine.
                                    </p>
                                    <Link to="/candidate" className="btn-secondary w-full inline-block">
                                        Go to My Dashboard
                                    </Link>
                                </motion.div>
                            ) : (
                                <div className="space-y-4">
                                    {applicationStatus === 'error' && (
                                        <div className="p-3 bg-danger/10 border border-danger/20 rounded-lg text-danger text-xs">
                                            {errorMessage}
                                        </div>
                                    )}

                                    {!user?.hasResume && user?.role === 'Candidate' && (
                                        <div className="p-4 bg-warning/10 border border-warning/20 rounded-xl mb-4">
                                            <p className="text-xs text-warning leading-relaxed">
                                                <strong>Note:</strong> You must upload a resume before you can apply. Our AI uses it to calculate your match score.
                                            </p>
                                            <Link to="/candidate" className="text-xs text-textMain font-bold underline mt-2 inline-block">
                                                Upload Now
                                            </Link>
                                        </div>
                                    )}

                                    <button
                                        onClick={handleApply}
                                        disabled={isApplying || !job.isActive || (user?.role === 'Recruiter')}
                                        className="btn-primary w-full py-3 flex items-center justify-center gap-2 group shadow-lg shadow-primary/20"
                                    >
                                        {isApplying ? (
                                            <><Loader2 className="h-5 w-5 animate-spin" /> Processing...</>
                                        ) : (
                                            <><Send className="h-5 w-5 transition-transform group-hover:translate-x-1" /> Submit Application</>
                                        )}
                                    </button>
                                    
                                    <p className="text-[10px] text-textMuted text-center mt-4">
                                        By applying, you agree to share your professional profile and resume data with the hiring team.
                                    </p>
                                </div>
                            )}
                        </AnimatePresence>
                    </div>

                    <div className="card bg-primary/5 border-primary/20">
                        <h3 className="text-sm font-bold text-primary mb-3">Matching Logic</h3>
                        <p className="text-xs text-textMuted leading-relaxed">
                            Our platform uses a weighted skill extraction algorithm to rank your profile. 
                            <br/><br/>
                            • 80% based on Skill Overlap
                            <br/>
                            • 20% based on Experience Level Match
                        </p>
                    </div>
                </div>
            </div>
        </div>
    );
};
