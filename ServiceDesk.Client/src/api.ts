
import axios from 'axios';
import type { Ticket, TicketInput, Status } from './types';

// ============================================================
// 1. HTTP CLIENT CONFIGURATION
// ============================================================

// Relative URL works in Vite (proxy) and ASP.NET's static-file host.
const http = axios.create({
    baseURL: '/api/tickets',
    timeout: 15000
});

// Allow additional time for ticket retrieval during Azure SQL resume.
const ticketListTimeout = 120000;


// ============================================================
// 2. API OPERATIONS
// ============================================================

export const api = {

    // Retrieve tickets with an extended timeout.
    list: async () => {
        const response = await http.get<Ticket[]>('', {
            timeout: ticketListTimeout
        });

        return response.data;
    },

    // Create a new ticket.
    create: async (input: TicketInput) => {
        const response = await http.post<Ticket>('', input);

        return response.data;
    },

    // Update an existing ticket.
    update: async (id: number, input: TicketInput) => {
        const response = await http.put<Ticket>(`/${id}`, input);

        return response.data;
    },

    // Change ticket status.
    status: async (id: number, status: Status) => {
        const response = await http.patch<Ticket>(
            `/${id}/status`,
            { status }
        );

        return response.data;
    },

    // Add a comment to an existing ticket.
    comment: async (id: number, author: string, body: string) => {
        const response = await http.post<Ticket>(
            `/${id}/comments`,
            { author, body }
        );

        return response.data;
    },

    // Delete an existing ticket.
    remove: async (id: number) => {
        await http.delete(`/${id}`);

        return id;
    }
};


// ============================================================
// 3. ERROR HANDLING
// ============================================================

export function errorMessage(e: unknown): string {

    if (axios.isAxiosError(e)) {

        // Handle requests that exceed the configured timeout.
        if (
            e.code === 'ECONNABORTED' ||
            e.code === 'ETIMEDOUT'
        ) {
            if (e.config?.method?.toLowerCase() === 'get') {
                return 'The service is taking longer than expected. ' +
                    'Please try refreshing the tickets.';
            }

            return 'The request timed out. Refresh the tickets ' +
                'to check whether your changes were saved before trying again.';
        }

        return e.response?.data?.title ?? e.message;
    }

    return e instanceof Error
        ? e.message
        : 'Unexpected error';
}
