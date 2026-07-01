import { useState, useEffect } from 'react';
import { useAuth } from '../../context/AuthContext';
import api from '../../services/api';
import { StatCard } from '../../components/dashboard/StatCard';
import { FileText, Clock, CheckCircle, TrendingUp, Award, Activity } from 'lucide-react';
import type { CandidateDashboardDto, CandidateDashboardApplicationDto, RecommendedJobDto } from '../../types';
import { ResumeUpload } from '../../components/dashboard/ResumeUpload';
import { Link } from 'react-router-dom';

export const CandidateDashboard = () => {
    const { user } = useAuth();
    const [data, setData] = useState<CandidateDashboardDto | null>(null);
    const [isLoading, setIsLoading] = useState(true);

    const fetchDashboardData = async () => {
        try {
            const response = await api.get<CandidateDashboardDto>('/dashboard/candidate');
            setData(response.data);
        } catch (error) {
            console.error('Failed to fetch dashboard data', error);
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
        fetchDashboardData();
    }, []);

    if (isLoading) {
        return <div className="p-8 text-center text-textMuted">Loading dashboard...</div>;
    }

    if (!user?.hasResume) {
        return (
            <div className="max-w-4xl mx-auto px-4 py-8">
                <div className="mb-8">
                    <h1 className="text-3xl font-bold text-textMain mb-2">Welcome, {user?.fullName}!</h1>
                    <p className="text-textMuted">Let's get started by uploading your resume so we can match you with the perfect job.</p>
                </div>
                <ResumeUpload onUploadSuccess={fetchDashboardData} />
            </div>
        );
    }

    return (
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="flex justify-between items-end mb-8">
                <div>
                    <h1 className="text-3xl font-bold text-textMain mb-2">Candidate Dashboard</h1>
                    <p className="text-textMuted">Track your applications and match scores</p>
                </div>
                {/* Could add a button to update resume here */}
            </div>

            {/* Stats Grid */}
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
                <StatCard 
                    title="Total Applications" 
                    value={data?.totalApplications || 0} 
                    icon={FileText} 
                />
                <StatCard 
                    title="Pending Review" 
                    value={data?.pendingApplications || 0} 
                    icon={Clock} 
                />
                <StatCard 
                    title="Shortlisted" 
                    value={data?.shortlistedCount || 0} 
                    icon={CheckCircle} 
                />
                <StatCard 
                    title="Highest Match Score" 
                    value={`${data?.highestMatchScore || 0}%`} 
                    icon={TrendingUp} 
                    trend="up"
                    trendValue="Top match"
                />
            </div>

            <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
                {/* Left Column: Recent Applications */}
                <div className="lg:col-span-2 space-y-6">
                    <div className="card">
                        <div className="flex justify-between items-center mb-6">
                            <h2 className="text-xl font-bold text-textMain">Recent Applications</h2>
                            <Link to="/jobs" className="text-sm text-primary hover:underline">Find more jobs</Link>
                        </div>
                        
                        {data?.recentApplications && data.recentApplications.length > 0 ? (
                            <div className="space-y-4">
                                {data.recentApplications.map((app: CandidateDashboardApplicationDto) => (
                                    <div key={app.id} className="p-4 bg-background border border-border rounded-lg flex flex-col sm:flex-row sm:items-center justify-between gap-4 transition-colors hover:border-primary/50">
                                        <div>
                                            <h3 className="font-semibold text-textMain text-lg">{app.jobTitle}</h3>
                                            <p className="text-xs text-textMuted mt-1">Applied: {new Date(app.appliedAt).toLocaleDateString()}</p>
                                        </div>
                                        <div className="flex items-center gap-4">
                                            <div className="text-right">
                                                <div className="text-sm text-textMuted">Match Score</div>
                                                <div className={`font-bold ${app.matchScore > 80 ? 'text-success' : app.matchScore > 60 ? 'text-warning' : 'text-textMain'}`}>
                                                    {app.matchScore}%
                                                </div>
                                            </div>
                                            <div className={`px-3 py-1 rounded-full text-xs font-medium ${
                                                app.status === 'Shortlisted' ? 'bg-success/10 text-success border border-success/20' :
                                                app.status === 'Rejected' ? 'bg-danger/10 text-danger border border-danger/20' :
                                                app.status === 'Reviewed' ? 'bg-primary/10 text-primary border border-primary/20' :
                                                'bg-surface text-textMuted border border-border'
                                            }`}>
                                                {app.status}
                                            </div>
                                        </div>
                                    </div>
                                ))}
                            </div>
                        ) : (
                            <div className="text-center py-8">
                                <Activity className="h-12 w-12 text-textMuted mx-auto mb-3 opacity-50" />
                                <p className="text-textMuted">You haven't applied to any jobs yet.</p>
                                <Link to="/jobs" className="btn-primary mt-4 inline-block">Browse Available Jobs</Link>
                            </div>
                        )}
                    </div>
                </div>

                {/* Right Column: Skills & Recommendations */}
                <div className="space-y-6">
                    <div className="card">
                        <h2 className="text-xl font-bold text-textMain mb-4 flex items-center gap-2">
                            <Award className="h-5 w-5 text-accent" />
                            Your Extracted Skills
                        </h2>
                        <div className="flex flex-wrap gap-2">
                            {data?.topSkills && data.topSkills.length > 0 ? (
                                data.topSkills.map((skill: string, index: number) => (
                                    <span key={index} className="px-3 py-1 bg-surface border border-border rounded-full text-xs text-textMain">
                                        {skill}
                                    </span>
                                ))
                            ) : (
                                <p className="text-sm text-textMuted">No specific skills detected.</p>
                            )}
                        </div>
                    </div>

                    <div className="card">
                        <h2 className="text-lg font-bold text-textMain mb-4">Recommended for You</h2>
                        {data?.recommendedJobs && data.recommendedJobs.length > 0 ? (
                            <div className="space-y-4">
                                {data.recommendedJobs.map((job: RecommendedJobDto) => (
                                    <Link key={job.id} to={`/jobs/${job.id}`} className="block p-3 bg-background border border-border rounded-lg hover:border-primary transition-colors">
                                        <h3 className="font-medium text-textMain text-sm">{job.title}</h3>
                                        <div className="flex justify-between items-center mt-2 text-xs text-textMuted">
                                            <span>{job.recruiterName}</span>
                                            <span>{job.location}</span>
                                        </div>
                                    </Link>
                                ))}
                            </div>
                        ) : (
                            <p className="text-sm text-textMuted">No new recommendations at this time.</p>
                        )}
                    </div>
                </div>
            </div>
        </div>
    );
};
