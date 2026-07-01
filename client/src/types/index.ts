export interface User {
    id: string;
    fullName: string;
    email: string;
    role: 'Candidate' | 'Recruiter';
    experienceLevel: string;
    hasResume: boolean;
}

export interface AuthResponse {
    token: string;
    expiration: string;
    user: User;
}

export interface Skill {
    id: number;
    name: string;
    category: string;
}

export interface SkillCategoryDto {
    category: string;
    skills: Skill[];
}

export interface Job {
    id: string;
    title: string;
    description: string;
    experienceLevel: string;
    location: string;
    isActive: boolean;
    createdAt: string;
    recruiter: {
        id: string;
        fullName: string;
        email: string;
    };
    requiredSkills: JobSkillDetail[];
    applicantCount: number;
}

export interface JobSkillDetail {
    skillId: number;
    skillName: string;
    category: string;
    weight: number;
    isRequired: boolean;
}

export interface JobListItem {
    id: string;
    title: string;
    experienceLevel: string;
    location: string;
    isActive: boolean;
    createdAt: string;
    recruiterName: string;
    requiredSkillCount: number;
    applicantCount: number;
    matchScore?: number;
}

export interface Application {
    id: string;
    jobId: string;
    jobTitle: string;
    matchScore: number;
    matchedSkills: string[];
    missingSkills: string[];
    status: 'Pending' | 'Reviewed' | 'Shortlisted' | 'Rejected';
    appliedAt: string;
}

export interface CandidateRanking {
    candidateId: string;
    applicationId: string;
    candidateName: string;
    candidateEmail: string;
    experienceLevel: string;
    matchScore: number;
    matchedSkills: string[];
    missingSkills: string[];
    status: string;
    appliedAt: string;
}

// Dashboard Types
export interface RecruiterDashboardDto {
    totalJobsPosted: number;
    activeJobs: number;
    totalApplicants: number;
    shortlistedCandidates: number;
    recentJobs: RecentJobDto[];
    topCandidates: TopCandidateDto[];
}

export interface RecentJobDto {
    jobId: string;
    jobTitle: string;
    applicantCount: number;
    highestScore: number;
    averageScore: number;
    isActive: boolean;
}

export interface TopCandidateDto {
    candidateId: string;
    candidateName: string;
    jobTitle: string;
    matchScore: number;
}

export interface CandidateDashboardDto {
    totalApplications: number;
    pendingApplications: number;
    shortlistedCount: number;
    highestMatchScore: number;
    recentApplications: CandidateDashboardApplicationDto[];
    topSkills: string[];
    recommendedJobs: RecommendedJobDto[];
}

export interface CandidateDashboardApplicationDto {
    id: string;
    jobTitle: string;
    matchScore: number;
    status: string;
    appliedAt: string;
}

export interface RecommendedJobDto {
    id: string;
    title: string;
    recruiterName: string;
    location: string;
    matchScore: number;
}
