import { useState, useCallback } from 'react';
import { useDropzone } from 'react-dropzone';
import { UploadCloud, File as FileIcon, X, CheckCircle, AlertCircle, Loader2 } from 'lucide-react';
import api from '../../services/api';
import { useAuth } from '../../context/AuthContext';

export const ResumeUpload = ({ onUploadSuccess }: { onUploadSuccess?: () => void }) => {
    const [file, setFile] = useState<File | null>(null);
    const [isUploading, setIsUploading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [success, setSuccess] = useState(false);
    const { updateUser } = useAuth();

    const onDrop = useCallback((acceptedFiles: File[]) => {
        setError(null);
        setSuccess(false);
        const selected = acceptedFiles[0];
        
        if (selected) {
            if (selected.size > 10 * 1024 * 1024) {
                setError('File size must be less than 10MB');
                return;
            }
            if (selected.type !== 'application/pdf') {
                setError('Only PDF files are accepted');
                return;
            }
            setFile(selected);
        }
    }, []);

    const { getRootProps, getInputProps, isDragActive } = useDropzone({
        onDrop,
        accept: { 'application/pdf': ['.pdf'] },
        maxFiles: 1
    });

    const handleUpload = async () => {
        if (!file) return;

        setIsUploading(true);
        setError(null);

        const formData = new FormData();
        formData.append('file', file);

        try {
            await api.post('/resume/upload', formData, {
                headers: { 'Content-Type': 'multipart/form-data' }
            });
            setSuccess(true);
            updateUser({ hasResume: true });
            if (onUploadSuccess) onUploadSuccess();
        } catch (err: any) {
            setError(err.response?.data?.message || 'Failed to upload resume. Please try again.');
        } finally {
            setIsUploading(false);
        }
    };

    return (
        <div className="card p-8">
            <h2 className="text-xl font-bold text-textMain mb-6 flex items-center gap-2">
                <FileIcon className="h-6 w-6 text-primary" />
                Upload Resume
            </h2>

            {error && (
                <div className="mb-6 p-4 bg-danger/10 border border-danger/20 rounded-lg flex items-start gap-3">
                    <AlertCircle className="h-5 w-5 text-danger shrink-0 mt-0.5" />
                    <p className="text-danger text-sm">{error}</p>
                </div>
            )}

            {success ? (
                <div className="p-8 text-center bg-success/5 border border-success/20 rounded-xl">
                    <div className="inline-flex items-center justify-center h-16 w-16 rounded-full bg-success/20 text-success mb-4">
                        <CheckCircle className="h-8 w-8" />
                    </div>
                    <h3 className="text-xl font-bold text-textMain mb-2">Resume Uploaded Successfully!</h3>
                    <p className="text-textMuted mb-6">Your skills have been extracted and matched against our job database.</p>
                    <button 
                        onClick={() => {setFile(null); setSuccess(false);}}
                        className="btn-secondary"
                    >
                        Upload a different resume
                    </button>
                </div>
            ) : (
                <>
                    <div 
                        {...getRootProps()} 
                        className={`border-2 border-dashed rounded-xl p-10 text-center cursor-pointer transition-all ${
                            isDragActive ? 'border-primary bg-primary/5' : 'border-border bg-background hover:bg-surface/50 hover:border-textMuted'
                        }`}
                    >
                        <input {...getInputProps()} />
                        <div className="inline-flex items-center justify-center h-16 w-16 rounded-full bg-surface mb-4">
                            <UploadCloud className="h-8 w-8 text-primary" />
                        </div>
                        <h3 className="text-lg font-semibold text-textMain mb-1">
                            {isDragActive ? 'Drop your PDF here' : 'Drag & Drop your resume here'}
                        </h3>
                        <p className="text-sm text-textMuted mb-4">or click to browse from your computer</p>
                        <p className="text-xs text-textMuted">Supports PDF files only, max 10MB</p>
                    </div>

                    {file && (
                        <div className="mt-6 p-4 bg-background border border-border rounded-lg flex items-center justify-between">
                            <div className="flex items-center gap-3 overflow-hidden">
                                <div className="p-2 bg-surface rounded text-primary shrink-0">
                                    <FileIcon className="h-5 w-5" />
                                </div>
                                <div className="truncate">
                                    <p className="text-sm font-medium text-textMain truncate">{file.name}</p>
                                    <p className="text-xs text-textMuted">{(file.size / (1024 * 1024)).toFixed(2)} MB</p>
                                </div>
                            </div>
                            <button 
                                onClick={() => setFile(null)}
                                className="p-2 text-textMuted hover:text-danger rounded-full transition-colors"
                            >
                                <X className="h-4 w-4" />
                            </button>
                        </div>
                    )}

                    <div className="mt-6 flex justify-end">
                        <button
                            onClick={handleUpload}
                            disabled={!file || isUploading}
                            className="btn-primary w-full sm:w-auto px-8"
                        >
                            {isUploading ? (
                                <span className="flex items-center justify-center gap-2">
                                    <Loader2 className="h-4 w-4 animate-spin" /> Uploading & Parsing...
                                </span>
                            ) : 'Upload Resume'}
                        </button>
                    </div>
                </>
            )}
        </div>
    );
};
