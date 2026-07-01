import { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import api from '../../services/api';
import type { CandidateRanking, Job } from '../../types';
import { 
    ChevronLeft, 
    ArrowUpDown, 
    Users, 
    Download, 
    CheckCircle, 
    XCircle,
    Clock,
    Search,
    Loader2,
    FileText,
    ExternalLink
} from 'lucide-react';

export const CandidateRankings = () => {
    const { jobId } = useParams<{ jobId: string }>();
    const [job, setJob] = useState<Job | null>(null);
    const [candidates, setCandidates] = useState<CandidateRanking[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [searchTerm, setSearchTerm] = useState('');
    const [minScore, setMinScore] = useState(0);

    const fetchData = async () => {
        setIsLoading(true);
        try {
            const [jobRes, rankRes] = await Promise.all([
                api.get<Job>(`/jobs/${jobId}`),
                api.get<CandidateRanking[]>(`/applications/rankings/${jobId}`)
            ]);
            setJob(jobRes.data);
            setCandidates(rankRes.data);
        } catch (error) {
            console.error('Failed to fetch rankings', error);
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
        fetchData();
    }, [jobId]);

    const handleUpdateStatus = async (appId: string, status: string) => {
        try {
            await api.patch(`/applications/${appId}/status`, { status });
            // Refresh local state or refetch
            setCandidates(prev => prev.map(c => 
                c.applicationId === appId ? { ...c, status } : c
            ));
        } catch (error) {
            alert('Failed to update status');
        }
    };

    const filteredCandidates = candidates.filter(c => 
        (c.candidateName.toLowerCase().includes(searchTerm.toLowerCase()) ||
         c.candidateEmail.toLowerCase().includes(searchTerm.toLowerCase())) &&
        c.matchScore >= minScore
    );

    if (isLoading) {
        return (
            <div className="flex h-[calc(100vh-4rem)] items-center justify-center">
                <Loader2 className="h-8 w-8 animate-spin text-primary" />
            </div>
        );
    }

    return (
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10">
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 mb-8">
                <div>
                    <Link to="/recruiter" className="inline-flex items-center gap-2 text-textMuted hover:text-textMain transition-colors mb-4">
                        <ChevronLeft className="h-4 w-4" /> Back to Dashboard
                    </Link>
                    <h1 className="text-3xl font-bold text-textMain">Candidate Rankings</h1>
                    <p className="text-textMuted mt-1">
                        Ranked list for <span className="text-textMain font-medium">{job?.title}</span>
                    </p>
                </div>
                
                <div className="flex gap-2">
                    <button className="btn-secondary flex items-center gap-2 text-sm">
                        <Download className="h-4 w-4" /> Export Report
                    </button>
                    <Link to={`/jobs/${jobId}`} className="btn-secondary flex items-center gap-2 text-sm">
                        <ExternalLink className="h-4 w-4" /> View Job Posting
                    </Link>
                </div>
            </div>

            {/* Filters Bar */}
            <div className="card mb-8 p-4">
                <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                    <div className="relative">
                        <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                            <Search className="h-4 w-4 text-textMuted" />
                        </div>
                        <input
                            type="text"
                            placeholder="Find by name or email..."
                            className="input-field pl-10 h-10"
                            value={searchTerm}
                            onChange={(e) => setSearchTerm(e.target.value)}
                        />
                    </div>
                    
                    <div className="flex items-center gap-4">
                        <label className="text-sm text-textMuted whitespace-nowrap">Min Score:</label>
                        <input
                            type="range"
                            min="0"
                            max="100"
                            className="w-full h-1.5 bg-border rounded-lg appearance-none cursor-pointer accent-primary"
                            value={minScore}
                            onChange={(e) => setMinScore(parseInt(e.target.value))}
                        />
                        <span className="text-sm font-bold text-primary w-10">{minScore}%</span>
                    </div>

                    <div className="flex items-center justify-end">
                        <p className="text-sm text-textMuted">
                            Showing <span className="text-textMain font-bold">{filteredCandidates.length}</span> candidates
                        </p>
                    </div>
                </div>
            </div>

            {/* Candidates Table/List */}
            <div className="card overflow-hidden !p-0">
                <div className="overflow-x-auto">
                    <table className="w-full text-left">
                        <thead className="bg-background border-b border-border">
                            <tr>
                                <th className="px-6 py-4 text-xs font-bold text-textMuted uppercase tracking-wider">Candidate</th>
                                <th className="px-6 py-4 text-xs font-bold text-textMuted uppercase tracking-wider text-center">
                                    <div className="flex items-center justify-center gap-1 cursor-pointer hover:text-textMain transition-colors">
                                        Match Score <ArrowUpDown className="h-3 w-3" />
                                    </div>
                                </th>
                                <th className="px-6 py-4 text-xs font-bold text-textMuted uppercase tracking-wider">Skills Overlap</th>
                                <th className="px-6 py-4 text-xs font-bold text-textMuted uppercase tracking-wider">Status</th>
                                <th className="px-6 py-4 text-xs font-bold text-textMuted uppercase tracking-wider text-right">Actions</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-border">
                            {filteredCandidates.length > 0 ? (
                                filteredCandidates.map((c) => (
                                    <tr key={c.applicationId} className="hover:bg-primary/5 transition-colors group">
                                        <td className="px-6 py-6">
                                            <div className="flex items-center gap-3">
                                                <div className="h-10 w-10 rounded-full bg-surface border border-border flex items-center justify-center text-primary font-bold">
                                                    {c.candidateName.charAt(0)}
                                                </div>
                                                <div>
                                                    <div className="text-sm font-bold text-textMain">{c.candidateName}</div>
                                                    <div className="text-xs text-textMuted">{c.candidateEmail}</div>
                                                    <div className="text-[10px] text-primary font-medium mt-1">{c.experienceLevel} Level</div>
                                                </div>
                                            </div>
                                        </td>
                                        <td className="px-6 py-6 text-center">
                                            <div className="inline-flex flex-col items-center">
                                                <div className={`text-xl font-black ${
                                                    c.matchScore >= 80 ? 'text-success' : 
                                                    c.matchScore >= 50 ? 'text-warning' : 'text-textMuted'
                                                }`}>
                                                    {c.matchScore}%
                                                </div>
                                                <div className="w-16 h-1 bg-border rounded-full mt-1 overflow-hidden">
                                                    <div 
                                                        className={`h-full ${c.matchScore >= 80 ? 'bg-success' : c.matchScore >= 50 ? 'bg-warning' : 'bg-textMuted'}`}
                                                        style={{ width: `${c.matchScore}%` }}
                                                    ></div>
                                                </div>
                                            </div>
                                        </td>
                                        <td className="px-6 py-6">
                                            <div className="flex flex-wrap gap-1 max-w-xs">
                                                {c.matchedSkills.slice(0, 4).map((skill, i) => (
                                                    <span key={i} className="px-2 py-0.5 bg-success/10 text-success border border-success/20 rounded text-[10px] whitespace-nowrap">
                                                        {skill}
                                                    </span>
                                                ))}
                                                {c.matchedSkills.length > 4 && (
                                                    <span className="px-2 py-0.5 bg-surface text-textMuted rounded text-[10px]">
                                                        +{c.matchedSkills.length - 4} more
                                                    </span>
                                                )}
                                                {c.matchedSkills.length === 0 && (
                                                    <span className="text-xs text-textMuted italic">No matches</span>
                                                )}
                                            </div>
                                        </td>
                                        <td className="px-6 py-6">
                                            <span className={`inline-flex items-center gap-1.5 px-3 py-1 rounded-full text-xs font-medium border ${
                                                c.status === 'Shortlisted' ? 'bg-success/10 text-success border-success/20' :
                                                c.status === 'Rejected' ? 'bg-danger/10 text-danger border-danger/20' :
                                                'bg-surface text-textMuted border-border'
                                            }`}>
                                                {c.status === 'Shortlisted' ? <CheckCircle className="h-3 w-3" /> :
                                                 c.status === 'Rejected' ? <XCircle className="h-3 w-3" /> :
                                                 <Clock className="h-3 w-3" />}
                                                {c.status}
                                            </span>
                                        </td>
                                        <td className="px-6 py-6 text-right">
                                            <div className="flex items-center justify-end gap-2">
                                                <button 
                                                    onClick={() => handleUpdateStatus(c.applicationId, 'Shortlisted')}
                                                    className={`p-2 rounded-lg transition-colors ${c.status === 'Shortlisted' ? 'text-success bg-success/10' : 'text-textMuted hover:text-success hover:bg-success/10'}`} 
                                                    title="Shortlist"
                                                >
                                                    <CheckCircle className="h-5 w-5" />
                                                </button>
                                                <button 
                                                    onClick={() => handleUpdateStatus(c.applicationId, 'Rejected')}
                                                    className={`p-2 rounded-lg transition-colors ${c.status === 'Rejected' ? 'text-danger bg-danger/10' : 'text-textMuted hover:text-danger hover:bg-danger/10'}`}
                                                    title="Reject"
                                                >
                                                    <XCircle className="h-5 w-5" />
                                                </button>
                                                <button className="p-2 text-textMuted hover:text-primary hover:bg-primary/10 rounded-lg transition-colors" title="View Resume">
                                                    <FileText className="h-5 w-5" />
                                                </button>
                                            </div>
                                        </td>
                                    </tr>
                                ))
                            ) : (
                                <tr>
                                    <td colSpan={5} className="px-6 py-20 text-center text-textMuted">
                                        <div className="flex flex-col items-center">
                                            <Users className="h-12 w-12 opacity-20 mb-4" />
                                            <p className="text-lg">No candidates match your filters.</p>
                                        </div>
                                    </td>
                                </tr>
                            )}
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    );
};
