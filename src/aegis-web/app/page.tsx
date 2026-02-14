import { Card } from "@/components/ui/card";
import { Badge } from "@/components/ui/Badge";
import { ShieldAlert, GitPullRequest, Activity, Lock } from "lucide-react";

export default function Home() {
    return (
        <main className="flex min-h-screen flex-col p-8 max-w-7xl mx-auto space-y-8">
            {/* Header */}
            <header className="flex justify-between items-center">
                <div>
                    <h1 className="text-4xl font-bold bg-clip-text text-transparent bg-gradient-to-r from-blue-400 to-purple-400">
                        Aegis Control Tower
                    </h1>
                    <p className="text-gray-400 mt-2">Governed Agentic Development Platform</p>
                </div>
                <div className="flex gap-4">
                    <Badge variant="success" className="px-3 py-1 text-sm">System Online</Badge>
                </div>
            </header>

            {/* Stats Row */}
            <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
                <StatsCard
                    title="Active PRs"
                    value="12"
                    icon={<GitPullRequest className="w-5 h-5 text-blue-400" />}
                    trend="+2 today"
                />
                <StatsCard
                    title="High Risk"
                    value="3"
                    icon={<ShieldAlert className="w-5 h-5 text-red-400" />}
                    trend="Requires action"
                    variant="danger"
                />
                <StatsCard
                    title="Policy Blocks"
                    value="1"
                    icon={<Lock className="w-5 h-5 text-orange-400" />}
                    trend="Auth Service"
                />
                <StatsCard
                    title="AI Redactions"
                    value="1.4k"
                    icon={<Activity className="w-5 h-5 text-purple-400" />}
                    trend="Safe"
                />
            </div>

            {/* Main Content */}
            <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
                {/* Recent PRs */}
                <div className="lg:col-span-2 space-y-6">
                    <h2 className="text-xl font-semibold text-gray-200">Processing Queue</h2>
                    <div className="space-y-4">
                        <PrRow
                            title="feat: Add new Auth Provider"
                            repo="auth-service"
                            author="damunk"
                            risk={85}
                            status="Analyzing"
                        />
                        <PrRow
                            title="fix: Payment gateway timeout"
                            repo="payments-api"
                            author="sarah-dev"
                            risk={45}
                            status="Policy Fail"
                        />
                        <PrRow
                            title="docs: Update README"
                            repo="aegis-core"
                            author="bot-writer"
                            risk={5}
                            status="Approved"
                        />
                    </div>
                </div>

                {/* Mock Heatmap / System Health */}
                <div className="space-y-6">
                    <h2 className="text-xl font-semibold text-gray-200">Risk Heatmap</h2>
                    <Card className="h-[300px] flex items-center justify-center bg-gradient-to-br from-red-500/5 to-blue-500/5">
                        <div className="text-center text-gray-500">
                            <p className="text-sm">Interactive visualization loading...</p>
                            {/* Recharts implementation would go here */}
                        </div>
                    </Card>

                    <h2 className="text-xl font-semibold text-gray-200">Active Incidents</h2>
                    <Card className="border-red-500/20 bg-red-500/5">
                        <div className="flex items-start gap-3">
                            <ShieldAlert className="w-5 h-5 text-red-400 mt-1" />
                            <div>
                                <h3 className="font-semibold text-red-100">Auth Service Latency</h3>
                                <p className="text-sm text-red-200/60 mt-1">Impacts: auth-service, user-api</p>
                                <Badge variant="error" className="mt-2">sev-1</Badge>
                            </div>
                        </div>
                    </Card>
                </div>
            </div>
        </main>
    );
}

function StatsCard({ title, value, icon, trend, variant = "neutral" }: any) {
    return (
        <Card className="hover:scale-[1.02] transition-transform">
            <div className="flex justify-between items-start">
                <div>
                    <p className="text-sm text-gray-400">{title}</p>
                    <p className="text-3xl font-bold mt-2 text-white">{value}</p>
                </div>
                <div className={`p-2 rounded-lg ${variant === 'danger' ? 'bg-red-500/20' : 'bg-white/5'}`}>
                    {icon}
                </div>
            </div>
            <p className="text-xs text-gray-500 mt-4">{trend}</p>
        </Card>
    );
}

function PrRow({ title, repo, author, risk, status }: any) {
    return (
        <Card className="p-4 flex items-center justify-between group cursor-pointer hover:bg-white/10">
            <div className="flex items-center gap-4">
                <div className={`w-2 h-12 rounded-full ${risk > 80 ? 'bg-red-500' : risk > 40 ? 'bg-yellow-500' : 'bg-green-500'}`} />
                <div>
                    <h3 className="font-medium text-white group-hover:text-blue-400 transition-colors">{title}</h3>
                    <p className="text-sm text-gray-400 flex gap-2 items-center mt-1">
                        <span>{repo}</span> • <span>@{author}</span>
                    </p>
                </div>
            </div>
            <div className="flex items-center gap-4">
                <div className="text-right">
                    <p className="text-xs text-gray-500">Risk Score</p>
                    <p className={`font-bold ${risk > 80 ? 'text-red-400' : 'text-gray-300'}`}>{risk}/100</p>
                </div>
                <Badge variant={risk > 80 ? 'error' : 'neutral'}>{status}</Badge>
            </div>
        </Card>
    )
}
