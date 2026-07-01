import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import api from '../../services/api';
import type { Skill, SkillCategoryDto } from '../../types';
import { 
    Trash2, 
    Save, 
    ChevronLeft, 
    Loader2, 
    Info, 
    Search,
    BrainCircuit,
    Wand2
} from 'lucide-react';

interface JobSkillForm {
    skillId: number;
    skillName: string;
    category: string;
    weight: number;
    isRequired: boolean;
}

export const JobCreate = () => {
    const navigate = useNavigate();
    const [isLoading, setIsLoading] = useState(false);
    const [isFetchingSkills, setIsFetchingSkills] = useState(true);
    const [categories, setCategories] = useState<SkillCategoryDto[]>([]);
    const [skillSearch, setSkillSearch] = useState('');
    
    const [formData, setFormData] = useState({
        title: '',
        description: '',
        experienceLevel: 'Mid',
        location: ''
    });

    const [selectedSkills, setSelectedSkills] = useState<JobSkillForm[]>([]);

    useEffect(() => {
        const fetchSkills = async () => {
            try {
                const response = await api.get<SkillCategoryDto[]>('/skills/categories');
                setCategories(response.data);
            } catch (error) {
                console.error('Failed to fetch skills', error);
            } finally {
                setIsFetchingSkills(false);
            }
        };
        fetchSkills();
    }, []);

    const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
        setFormData({ ...formData, [e.target.name]: e.target.value });
    };

    const addSkill = (skill: Skill) => {
        if (selectedSkills.some(s => s.skillId === skill.id)) return;
        
        setSelectedSkills([...selectedSkills, {
            skillId: skill.id,
            skillName: skill.name,
            category: skill.category,
            weight: 3,
            isRequired: false
        }]);
        setSkillSearch('');
    };

    const removeSkill = (index: number) => {
        setSelectedSkills(selectedSkills.filter((_, i) => i !== index));
    };

    const updateSkillWeight = (index: number, weight: number) => {
        const updated = [...selectedSkills];
        updated[index].weight = weight;
        setSelectedSkills(updated);
    };

    const toggleSkillRequired = (index: number) => {
        const updated = [...selectedSkills];
        updated[index].isRequired = !updated[index].isRequired;
        setSelectedSkills(updated);
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        if (selectedSkills.length === 0) {
            alert('Please add at least one skill requirement.');
            return;
        }

        setIsLoading(true);
        try {
            await api.post('/jobs', {
                ...formData,
                requiredSkills: selectedSkills.map(s => ({
                    skillId: s.skillId,
                    weight: s.weight,
                    isRequired: s.isRequired
                }))
            });
            navigate('/recruiter');
        } catch (error) {
            alert('Failed to create job posting.');
            console.error(error);
        } finally {
            setIsLoading(false);
        }
    };

    // Filter available skills based on search
    const filteredSkills = categories.flatMap(c => c.skills)
        .filter(s => s.name.toLowerCase().includes(skillSearch.toLowerCase()))
        .filter(s => !selectedSkills.some(ss => ss.skillId === s.id))
        .slice(0, 10);

    return (
        <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-10">
            <button 
                onClick={() => navigate(-1)} 
                className="inline-flex items-center gap-2 text-textMuted hover:text-textMain transition-colors mb-8"
            >
                <ChevronLeft className="h-4 w-4" /> Cancel & Return
            </button>

            <form onSubmit={handleSubmit} className="grid grid-cols-1 lg:grid-cols-3 gap-8">
                {/* Left: General Info */}
                <div className="lg:col-span-2 space-y-6">
                    <div className="card">
                        <h2 className="text-xl font-bold text-textMain mb-6 underline decoration-accent underline-offset-8 decoration-2">
                            Basic Job Information
                        </h2>
                        
                        <div className="space-y-4">
                            <div>
                                <label className="block text-sm font-medium text-textMuted mb-2">Job Title</label>
                                <input
                                    type="text"
                                    name="title"
                                    required
                                    className="input-field"
                                    placeholder="e.g. Senior Backend Engineer"
                                    value={formData.title}
                                    onChange={handleChange}
                                />
                            </div>

                            <div className="grid grid-cols-2 gap-4">
                                <div>
                                    <label className="block text-sm font-medium text-textMuted mb-2">Experience Level</label>
                                    <select
                                        name="experienceLevel"
                                        className="input-field appearance-none bg-background text-textMain"
                                        value={formData.experienceLevel}
                                        onChange={handleChange}
                                    >
                                        <option value="Entry">Entry Level</option>
                                        <option value="Junior">Junior</option>
                                        <option value="Mid">Mid Level</option>
                                        <option value="Senior">Senior</option>
                                        <option value="Lead">Lead Level</option>
                                    </select>
                                </div>
                                <div>
                                    <label className="block text-sm font-medium text-textMuted mb-2">Location</label>
                                    <input
                                        type="text"
                                        name="location"
                                        required
                                        className="input-field"
                                        placeholder="e.g. Remote / New York"
                                        value={formData.location}
                                        onChange={handleChange}
                                    />
                                </div>
                            </div>

                            <div>
                                <label className="block text-sm font-medium text-textMuted mb-2">Full Description</label>
                                <textarea
                                    name="description"
                                    required
                                    rows={8}
                                    className="input-field resize-none py-3"
                                    placeholder="Write a clear, concise description of the role, responsibilities, and team culture."
                                    value={formData.description}
                                    onChange={handleChange}
                                ></textarea>
                            </div>
                        </div>
                    </div>

                    {/* Skill Selection Section */}
                    <div className="card">
                        <h2 className="text-xl font-bold text-textMain mb-6 flex items-center gap-2">
                            <BrainCircuit className="h-6 w-6 text-primary" />
                            AI Scoring Criteria (Skills)
                        </h2>

                        <div className="mb-6 relative">
                            <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                                <Search className="h-5 w-5 text-textMuted" />
                            </div>
                            <input
                                type="text"
                                placeholder="Search skills (e.g. React, C#, SQL)..."
                                className="input-field pl-10"
                                value={skillSearch}
                                onChange={(e) => setSkillSearch(e.target.value)}
                            />
                            
                            {skillSearch && (
                                <div className="absolute top-full left-0 w-full mt-2 bg-surface border border-border rounded-xl shadow-2xl z-50 overflow-hidden">
                                    {isFetchingSkills ? (
                                        <div className="p-4 text-center text-sm text-textMuted">Loading skills...</div>
                                    ) : filteredSkills.length > 0 ? (
                                        filteredSkills.map(skill => (
                                            <button
                                                key={skill.id}
                                                type="button"
                                                onClick={() => addSkill(skill)}
                                                className="w-full p-3 text-left hover:bg-primary/20 hover:text-textMain text-sm border-b border-border/50 last:border-0 transition-colors"
                                            >
                                                <span className="font-bold">{skill.name}</span>
                                                <span className="text-xs text-textMuted ml-2 italic">({skill.category})</span>
                                            </button>
                                        ))
                                    ) : (
                                        <div className="p-4 text-center text-sm text-textMuted">No matching skills found.</div>
                                    )}
                                </div>
                            )}
                        </div>

                        {/* Selected Skills List */}
                        <div className="space-y-4">
                            {selectedSkills.length > 0 ? (
                                selectedSkills.map((skill, index) => (
                                    <div key={skill.skillId} className="p-4 bg-background border border-border rounded-xl">
                                        <div className="flex justify-between items-start mb-4">
                                            <div>
                                                <span className="text-textMain font-bold">{skill.skillName}</span>
                                                <p className="text-[10px] text-textMuted uppercase tracking-tighter">{skill.category}</p>
                                            </div>
                                            <button 
                                                type="button"
                                                onClick={() => removeSkill(index)}
                                                className="text-textMuted hover:text-danger p-1 transition-colors"
                                            >
                                                <Trash2 className="h-4 w-4" />
                                            </button>
                                        </div>
                                        
                                        <div className="flex flex-col sm:flex-row items-center gap-6">
                                            <div className="flex-1 w-full">
                                                <div className="flex justify-between items-center mb-1">
                                                    <label className="text-xs text-textMuted">Algorithm Weight (Priority)</label>
                                                    <span className="text-xs font-bold text-primary">{skill.weight}/5</span>
                                                </div>
                                                <input
                                                    type="range"
                                                    min="1"
                                                    max="5"
                                                    step="1"
                                                    className="w-full h-1.5 bg-border rounded-lg appearance-none cursor-pointer accent-primary"
                                                    value={skill.weight}
                                                    onChange={(e) => updateSkillWeight(index, parseInt(e.target.value))}
                                                />
                                            </div>
                                            <div className="flex items-center gap-2 self-end sm:self-center">
                                                <input
                                                    type="checkbox"
                                                    id={`req-${skill.skillId}`}
                                                    checked={skill.isRequired}
                                                    onChange={() => toggleSkillRequired(index)}
                                                    className="w-4 h-4 rounded border-border text-primary focus:ring-primary bg-background ring-offset-background"
                                                />
                                                <label htmlFor={`req-${skill.skillId}`} className="text-xs text-textMain cursor-pointer select-none">
                                                    Required
                                                </label>
                                            </div>
                                        </div>
                                    </div>
                                ))
                            ) : (
                                <div className="text-center py-10 border-2 border-dashed border-border rounded-xl">
                                    <Wand2 className="h-10 w-10 text-textMuted mx-auto mb-3 opacity-30" />
                                    <p className="text-sm text-textMuted">Add skills to define the ranking criteria for this job.</p>
                                </div>
                            )}
                        </div>
                    </div>
                </div>

                {/* Right Sidebar: Publishing Settings */}
                <div className="space-y-6">
                    <div className="card sticky top-24">
                        <h3 className="text-sm font-bold text-textMuted uppercase tracking-widest mb-6 border-b border-border pb-2">
                            Job Controls
                        </h3>
                        
                        <div className="p-4 bg-primary/5 border border-primary/20 rounded-xl mb-6 flex gap-3">
                            <Info className="h-5 w-5 text-primary shrink-0" />
                            <p className="text-[11px] text-textMuted leading-relaxed">
                                Once published, our AI will begin ranking applicants automatically using your chosen weights.
                            </p>
                        </div>

                        <button
                            type="submit"
                            disabled={isLoading}
                            className="btn-primary w-full py-3 flex items-center justify-center gap-2 shadow-lg shadow-primary/20"
                        >
                            {isLoading ? (
                                <><Loader2 className="h-5 w-5 animate-spin" /> Publishing...</>
                            ) : (
                                <><Save className="h-5 w-5" /> Post Job Vacancy</>
                            )}
                        </button>
                    </div>
                </div>
            </form>
        </div>
    );
};
