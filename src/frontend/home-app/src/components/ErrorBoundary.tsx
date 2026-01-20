import React, { Component, ErrorInfo, ReactNode } from 'react';

interface Props {
    children: ReactNode;
}

interface State {
    hasError: boolean;
    error: Error | null;
}

class ErrorBoundary extends Component<Props, State> {
    public state: State = {
        hasError: false,
        error: null,
    };

    public static getDerivedStateFromError(error: Error): State {
        return { hasError: true, error };
    }

    public componentDidCatch(error: Error, errorInfo: ErrorInfo) {
        console.error('Uncaught error:', error, errorInfo);
    }

    public render() {
        if (this.state.hasError) {
            return (
                <div className="p-4 border border-red-200 rounded-lg bg-red-50 text-red-600 mb-8 mx-4">
                    <h3 className="font-semibold text-lg">Cart Component Failed</h3>
                    <p className="text-sm mt-1">Something went wrong while loading the cart.</p>
                    <details className="mt-2 text-xs text-gray-500 cursor-pointer">
                        <summary>Error Details</summary>
                        <pre className="mt-2 whitespace-pre-wrap overflow-auto">
                            {this.state.error?.toString()}
                        </pre>
                    </details>
                </div>
            );
        }

        return this.props.children;
    }
}

export default ErrorBoundary;
