import React from 'react';

type TimelineStatus = 'completed' | 'current' | 'pending';

export interface NCTimelineProps {
    children: React.ReactNode;
    className?: string;
}

export const NCTimeline: React.FC<NCTimelineProps> = ({ children, className }) => {
    return (
        <div className={["relative pl-5", className].filter(Boolean).join(" ")}>
            <div className="absolute left-2 top-0 bottom-0 border-l border-divider" aria-hidden="true" />
            <div className="space-y-3">
                {children}
            </div>
        </div>
    );
};

export interface NCTimelineItemProps {
    title: string;
    description?: string;
    time?: string;
    status?: TimelineStatus;
}

export const NCTimelineItem: React.FC<NCTimelineItemProps> = ({ title, description, time, status = 'pending' }) => {
    const dotColor =
        status === 'completed'
            ? 'bg-success-500'
            : status === 'current'
                ? 'bg-primary'
                : 'bg-default-400';

    return (
        <div className="relative">
            <div className={["absolute -left-0.5 top-1 w-2 h-2 rounded-full", dotColor].join(" ")} aria-hidden="true" />
            <div className="ml-4">
                <div className="text-sm text-foreground font-medium">{title}</div>
                {description && <div className="text-xs text-default-500">{description}</div>}
                {time && <div className="text-xs text-default-500">{time}</div>}
            </div>
        </div>
    );
};

export default NCTimeline;

