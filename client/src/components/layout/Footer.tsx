import { Mail } from 'lucide-react';
import { FaGithub, FaLinkedin } from 'react-icons/fa';

export const Footer = () => {
    return (
        <footer className="w-full border-t border-border bg-surface/50 py-8 mt-auto backdrop-blur-md">
            <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 text-center">
                <p className="text-textMuted mb-6 text-sm font-medium uppercase tracking-wider">Built with passion by</p>
                <div className="flex flex-col sm:flex-row items-center justify-center gap-8 sm:gap-16">
                    {/* Developer: Asma Channa */}
                    <div className="flex flex-col items-center group">
                        <span className="text-textMain font-semibold text-lg mb-3 block group-hover:text-primary transition-colors">Asma Channa</span>
                        <div className="flex gap-4">
                            <a href="https://www.linkedin.com/in/iasmachanna" target="_blank" rel="noopener noreferrer" className="text-textMuted hover:text-primary transition-transform hover:scale-110" title="LinkedIn">
                                <FaLinkedin className="h-5 w-5" />
                            </a>
                            <a href="https://www.github.com/asma-13" target="_blank" rel="noopener noreferrer" className="text-textMuted hover:text-primary transition-transform hover:scale-110" title="GitHub">
                                <FaGithub className="h-5 w-5" />
                            </a>
                            <a href="mailto:iasma.channa@gmail.com" className="text-textMuted hover:text-primary transition-transform hover:scale-110" title="Email">
                                <Mail className="h-5 w-5" />
                            </a>
                        </div>
                    </div>

                    <div className="hidden sm:block h-12 w-px bg-border"></div>

                    {/* Developer: Usman Sarwar */}
                    <div className="flex flex-col items-center group">
                        <span className="text-textMain font-semibold text-lg mb-3 block group-hover:text-primary transition-colors">Usman Sarwar</span>
                        <div className="flex gap-4">
                            <a href="https://www.linkedin.com/in/muhammad-usman-018535253" target="_blank" rel="noopener noreferrer" className="text-textMuted hover:text-primary transition-transform hover:scale-110" title="LinkedIn">
                                <FaLinkedin className="h-5 w-5" />
                            </a>
                            <a href="https://www.github.com/Usmansarwar143" target="_blank" rel="noopener noreferrer" className="text-textMuted hover:text-primary transition-transform hover:scale-110" title="GitHub">
                                <FaGithub className="h-5 w-5" />
                            </a>
                            <a href="mailto:usmanwerke@gmail.com" className="text-textMuted hover:text-primary transition-transform hover:scale-110" title="Email">
                                <Mail className="h-5 w-5" />
                            </a>
                        </div>
                    </div>
                </div>
                <div className="mt-8 text-xs text-textMuted/60">
                    &copy; {new Date().getFullYear()} WorkSphere. All rights reserved.
                </div>
            </div>
        </footer>
    );
};
