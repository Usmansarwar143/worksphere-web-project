import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import api from '../../services/api';
import { StatCard } from '../../components/dashboard/StatCard';
import { Briefcase, Users, Star, BarChart3, Plus } from 'lucide-react';
import type { RecruiterDashboardDto, RecentJobDto, TopCandidateDto } from '../../types';

export const RecruiterDashboard = () => {
    const [data, setData] = useState<RecruiterDashboardDto | null>(null);
    const [isLoading, setIsLoading] = useState(true);

    useEffect(() => {
        const fetchDashboardData = async () => {
            try {
                const response = await api.get<RecruiterDashboardDto>('/dashboard/recruiter');
                setData(response.data);
            } catch (error) {
                console.error('Failed to fetch dashboard data', error);
            } finally {
                setIsLoading(false);
            }
        };

        fetchDashboardData();
    }, []);

    if (isLoading) {
        return <div className="p-8 text-center text-textMuted">Loading dashboard...</div>;
    }

    return (
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="flex justify-between items-end mb-8">
                <div>
                    <h1 className="text-3xl font-bold text-textMain mb-2">Recruiter Dashboard</h1>
                    <p className="text-textMuted">Overview of your jobs and candidates</p>
                </div>
                <Link to="/jobs/create" className="btn-primary flex items-center gap-2">
                    <Plus className="h-4 w-4" /> Post New Job
                </Link>
            </div>

            {/* Stats Grid */}
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
                <StatCard 
                    title="Active Jobs" 
                    value={data?.activeJobs || 0} 
                    icon={Briefcase} 
                    description={`Total posted: ${data?.totalJobsPosted || 0}`}
                />
                <StatCard 
                    title="Total Applicants" 
                    value={data?.totalApplicants || 0} 
                    icon={Users} 
                />
                <StatCard 
                    title="Shortlisted Candidates" 
                    value={data?.shortlistedCandidates || 0} 
                    icon={Star} 
                />
                <StatCard 
                    title="Top Candidate Match" 
                    value={data?.topCandidates.length ? `${data.topCandidates[0].matchScore}%` : 'N/A'} 
                    icon={BarChart3} 
                    trend="up"
                    trendValue="Best Score"
                />
            </div>

            <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
                {/* Recent Jobs Overview */}
                <div className="card">
                    <div className="flex justify-between items-center mb-6">
                        <h2 className="text-lg font-bold text-textMain">Recent Job Postings</h2>
                        <Link to="/my-jobs" className="text-sm text-primary hover:underline">View all</Link>
                    </div>
                    
                    {data?.recentJobs && data.recentJobs.length > 0 ? (
                        <div className="space-y-4">
                            {data.recentJobs.map((job: RecentJobDto) => (
                                <Link key={job.jobId} to={`/jobs/${job.jobId}/candidates`} className="block p-4 bg-background border border-border rounded-lg hover:border-primary transition-colors">
                                    <div className="flex justify-between items-start mb-2">
                                        <h3 className="font-semibold text-textMain">{job.jobTitle}</h3>
                                        <span className={`text-xs px-2 py-1 rounded-full ${job.isActive ? 'bg-success/10 text-success' : 'bg-surface text-textMuted'}`}>
                                            {job.isActive ? 'Active' : 'Closed'}
                                        </span>
                                    </div>
                                    <div className="grid grid-cols-3 gap-2 text-center text-xs mt-3 bg-surface p-2 rounded">
                                        <div>
                                            <div className="text-textMuted mb-1">Applicants</div>
                                            <div className="font-bold text-textMain">{job.applicantCount}</div>
                                        </div>
                                        <div>
                                            <div className="text-textMuted mb-1">Avg Score</div>
                                            <div className="font-bold text-textMain">{job.averageScore}%</div>
                                        </div>
                                        <div>
                                            <div className="text-textMuted mb-1">Top Score</div>
                                            <div className="font-bold text-accent">{job.highestScore}%</div>
                                        </div>
                                    </div>
                                </Link>
                            ))}
                        </div>
                    ) : (
                        <div className="text-center py-8">
                            <p className="text-textMuted mb-4">You haven't posted any jobs yet.</p>
                            <Link to="/jobs/create" className="btn-primary">Create Your First Job</Link>
                        </div>
                    )}
                </div>

                {/* Top Candidates Across All Jobs */}
                <div className="space-y-6">
                    <div className="card">
                        <h2 className="text-lg font-bold text-textMain mb-6">Top Candidates (Platform Wide)</h2>
                        
                        {data?.topCandidates && data.topCandidates.length > 0 ? (
                            <div className="space-y-4">
                                {data.topCandidates.map((candidate: TopCandidateDto) => (
                                    <div key={`${candidate.candidateId}-${candidate.jobTitle}`} className="flex items-center justify-between p-3 border-b border-border last:border-0 pb-3">
                                        <div>
                                            <p className="font-medium text-textMain text-sm">{candidate.candidateName}</p>
                                            <p className="text-xs text-textMuted truncate max-w-[200px]">For: {candidate.jobTitle}</p>
                                        </div>
                                        <div className="flex items-center gap-3">
                                            <div className="text-right">
                                                <div className="text-xs text-textMuted">Match</div>
                                                <div className={`text-sm font-bold ${candidate.matchScore > 80 ? 'text-success' : 'text-primary'}`}>
                                                    {candidate.matchScore}%
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                ))}
                            </div>
                        ) : (
                            <p className="text-sm text-textMuted py-4 text-center">No candidates available yet.</p>
                        )}
                    </div>
                </div>
            </div>
        </div>
    );
};
