import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import api from '../../services/api';
import type { JobListItem } from '../../types';
import { Search, MapPin, Briefcase, Filter, ArrowRight, Loader2 } from 'lucide-react';

export const JobList = () => {
    const [jobs, setJobs] = useState<JobListItem[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [searchQuery, setSearchQuery] = useState('');
    const [filters, setFilters] = useState({
        experienceLevel: '',
        location: ''
    });

    const fetchJobs = async () => {
        setIsLoading(true);
        try {
            const params: any = {};
            if (searchQuery) params.keyword = searchQuery;
            if (filters.experienceLevel) params.experienceLevel = filters.experienceLevel;
            if (filters.location) params.location = filters.location;

            const endpoint = searchQuery || filters.experienceLevel || filters.location 
                ? '/jobs/search' 
                : '/jobs';
            
            const response = await api.get<JobListItem[]>(endpoint, { params });
            setJobs(response.data);
        } catch (error) {
            console.error('Failed to fetch jobs', error);
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
        fetchJobs();
    }, []);

    const handleSearch = (e: React.FormEvent) => {
        e.preventDefault();
        fetchJobs();
    };

    return (
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="mb-10">
                <h1 className="text-3xl font-bold text-textMain mb-2">Explore Opportunities</h1>
                <p className="text-textMuted">Discover roles that match your skills and experience</p>
            </div>

            {/* Search and Filter Bar */}
            <div className="card mb-8">
                <form onSubmit={handleSearch} className="grid grid-cols-1 md:grid-cols-4 gap-4">
                    <div className="md:col-span-2 relative">
                        <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                            <Search className="h-5 w-5 text-textMuted" />
                        </div>
                        <input
                            type="text"
                            placeholder="Search by title, skills, or company..."
                            className="input-field pl-10"
                            value={searchQuery}
                            onChange={(e) => setSearchQuery(e.target.value)}
                        />
                    </div>
                    <div className="relative">
                        <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                            <Briefcase className="h-4 w-4 text-textMuted" />
                        </div>
                        <select
                            className="input-field pl-9 appearance-none bg-background text-textMain"
                            value={filters.experienceLevel}
                            onChange={(e) => setFilters({...filters, experienceLevel: e.target.value})}
                        >
                            <option value="">All Levels</option>
                            <option value="Entry">Entry Level</option>
                            <option value="Junior">Junior</option>
                            <option value="Mid">Mid Level</option>
                            <option value="Senior">Senior</option>
                            <option value="Lead">Lead Level</option>
                        </select>
                    </div>
                    <button type="submit" className="btn-primary flex items-center justify-center gap-2">
                        <Filter className="h-4 w-4" /> Search Jobs
                    </button>
                </form>
            </div>

            {/* Job List Grid */}
            {isLoading ? (
                <div className="flex flex-col items-center justify-center py-20">
                    <Loader2 className="h-10 w-10 animate-spin text-primary mb-4" />
                    <p className="text-textMuted font-medium">Scanning for the best opportunities...</p>
                </div>
            ) : jobs.length > 0 ? (
                <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                    {jobs.map((job) => (
                        <div key={job.id} className="card group relative flex flex-col hover:border-primary/50 transition-all duration-300">
                            {job.matchScore !== undefined && (
                                <div className={`absolute top-4 right-4 px-3 py-1 rounded-full text-xs font-bold border ${
                                    job.matchScore >= 80 ? 'bg-success/10 text-success border-success/30' : 
                                    job.matchScore >= 50 ? 'bg-warning/10 text-warning border-warning/30' : 
                                    'bg-surface text-textMuted border-border'
                                }`}>
                                    {job.matchScore}% Match
                                </div>
                            )}

                            <div className="flex-1">
                                <h3 className="text-xl font-bold text-textMain mb-2 group-hover:text-primary transition-colors">
                                    {job.title}
                                </h3>
                                <div className="flex flex-wrap gap-4 text-sm text-textMuted mb-6">
                                    <div className="flex items-center gap-1.5">
                                        <Briefcase className="h-4 w-4" />
                                        <span>{job.experienceLevel}</span>
                                    </div>
                                    <div className="flex items-center gap-1.5">
                                        <MapPin className="h-4 w-4" />
                                        <span>{job.location}</span>
                                    </div>
                                </div>
                                <div className="flex items-center justify-between mt-auto">
                                    <div className="text-xs text-textMuted">
                                        Posted {new Date(job.createdAt).toLocaleDateString()}
                                    </div>
                                    <Link 
                                        to={`/jobs/${job.id}`} 
                                        className="inline-flex items-center gap-2 font-semibold text-primary hover:text-textMain transition-colors"
                                    >
                                        View Details <ArrowRight className="h-4 w-4" />
                                    </Link>
                                </div>
                            </div>
                        </div>
                    ))}
                </div>
            ) : (
                <div className="card py-20 text-center">
                    <p className="text-textMuted text-lg">No jobs found matching your criteria.</p>
                    <button 
                        onClick={() => {setSearchQuery(''); setFilters({experienceLevel: '', location: ''}); fetchJobs();}} 
                        className="text-primary hover:underline mt-2 font-medium"
                    >
                        Clear all filters
                    </button>
                </div>
            )}
        </div>
    );
};
