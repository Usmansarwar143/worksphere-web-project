export interface StatCardProps {
    title: string;
    value: string | number;
    icon: React.ElementType;
    description?: string;
    trend?: 'up' | 'down' | 'neutral';
    trendValue?: string;
}

export const StatCard = ({ title, value, icon: Icon, description, trend, trendValue }: StatCardProps) => {
    return (
        <div className="card">
            <div className="flex items-center justify-between mb-4">
                <h3 className="text-sm font-medium text-textMuted">{title}</h3>
                <div className="p-2 bg-background rounded-lg border border-border">
                    <Icon className="h-5 w-5 text-primary" />
                </div>
            </div>
            
            <div className="mt-2 flex items-baseline gap-2">
                <p className="text-3xl font-bold text-textMain">{value}</p>
                {trendValue && (
                    <span className={`text-xs font-medium px-2 py-0.5 rounded-full ${
                        trend === 'up' ? 'bg-success/10 text-success' : 
                        trend === 'down' ? 'bg-danger/10 text-danger' : 
                        'bg-warning/10 text-warning'
                    }`}>
                        {trend === 'up' ? '↑' : trend === 'down' ? '↓' : '-'} {trendValue}
                    </span>
                )}
            </div>
            
            {description && (
                <p className="text-xs text-textMuted mt-2">{description}</p>
            )}
        </div>
    );
};
