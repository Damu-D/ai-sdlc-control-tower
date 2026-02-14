import { cn } from "@/lib/utils";

interface CardProps extends React.HTMLAttributes<HTMLDivElement> {
    children: React.ReactNode;
}

export function Card({ children, className, ...props }: CardProps) {
    return (
        <div
            className={cn(
                "bg-white/5 backdrop-blur-xl border border-white/10 rounded-2xl shadow-xl p-6 transition-all hover:bg-white/10",
                className
            )}
            {...props}
        >
            {children}
        </div>
    );
}
