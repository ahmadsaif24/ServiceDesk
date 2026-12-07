import { useCallback, useEffect, useMemo, useRef, useState } from 'react';

import { useAppDispatch, useAppSelector } from './store';
import { loadTickets, saveTicket, clearError } from './features/tickets';

import { usePreferences } from './context/Preferences';
import { useDebounce } from './hooks/useDebounce';

import { TicketTable } from './components/TicketTable';
import { TicketForm } from './components/TicketForm';
import { TicketDetail } from './components/TicketDetail';

import { statuses, type Status, type TicketInput } from './types';


export default function App() {

    // ========================================================
    // REDUX STATE
    // ========================================================

    const dispatch = useAppDispatch();

    const { items, busy, error } = useAppSelector(
        state => state.tickets
    );


    // ========================================================
    // CONTEXT STATE
    // ========================================================

    const {
        state: preferences,
        dispatch: prefDispatch
    } = usePreferences();


    // ========================================================
    // LOCAL COMPONENT STATE
    // ========================================================

    const [loadingTickets, setLoadingTickets] = useState(false);
    const [slowLoading, setSlowLoading] = useState(false);

    // Guard against overlapping list requests, including repeated mount effects.
    const listRequestInProgress = useRef(false);

    const [search, setSearch] = useState('');

    const [filter, setFilter] = useState<Status | 'All'>('All');

    const [selected, setSelected] = useState<number | null>(null);

    const [mode, setMode] = useState<
        'detail' | 'new' | 'edit'
    >('detail');

    // Delay search processing until the user pauses typing.
    const debounced = useDebounce(search);


    // ========================================================
    // SIDE EFFECTS
    // ========================================================

    // Track list retrieval separately from other Redux busy operations.
    const refreshTickets = useCallback(async () => {
        if (listRequestInProgress.current) {
            return;
        }

        listRequestInProgress.current = true;
        setLoadingTickets(true);
        setSlowLoading(false);

        try {
            await dispatch(loadTickets());
        } finally {
            listRequestInProgress.current = false;
            setLoadingTickets(false);
            setSlowLoading(false);
        }
    }, [dispatch]);

    // Retrieve tickets from the API when the component mounts.
    useEffect(() => {
        void refreshTickets();
    }, [refreshTickets]);

    // Show an explanatory message only if retrieval takes longer than usual.
    useEffect(() => {
        if (!loadingTickets) {
            return;
        }

        const timer = window.setTimeout(() => {
            setSlowLoading(true);
        }, 5000);

        // Cancel the timer when loading finishes or the component unmounts.
        return () => window.clearTimeout(timer);
    }, [loadingTickets]);


    // ========================================================
    // DERIVED DATA
    // ========================================================

    // Filter and sort tickets for display.
    // Do not maintain a separate copy of these tickets in state.
    const visible = useMemo(() => {

        return items
            .filter(ticket => {

                const matchesStatus =
                    filter === 'All' ||
                    ticket.status === filter;

                const searchableText =
                    `${ticket.title} ${ticket.requester}`
                        .toLowerCase();

                const matchesSearch = searchableText.includes(
                    debounced.toLowerCase()
                );

                return matchesStatus && matchesSearch;
            })
            .sort((firstTicket, secondTicket) =>
                secondTicket.updatedAt.localeCompare(
                    firstTicket.updatedAt
                )
            );

    }, [items, filter, debounced]);


    // Calculate the number of tickets for each status.
    const totals = useMemo(() => {

        return statuses.map(status => ({
            status: status,
            count: items.filter(
                ticket => ticket.status === status
            ).length
        }));

    }, [items]);


    // Retrieve the currently selected ticket from Redux state.
    const ticket = items.find(
        ticket => ticket.id === selected
    );


    // ========================================================
    // EVENT HANDLERS
    // ========================================================

    // Create a ticket or update the selected ticket.
    async function save(input: TicketInput) {

        const ticketId =
            mode === 'edit'
                ? selected ?? undefined
                : undefined;

        const result = await dispatch(
            saveTicket({
                id: ticketId,
                input: input
            })
        ).unwrap();

        // Display the saved ticket after a successful request.
        setSelected(result.id);
        setMode('detail');
    }


    function handleNewTicket() {
        setMode('new');
        setSelected(null);
    }


    function handleSelectTicket(id: number) {
        setSelected(id);
        setMode('detail');
    }


    function handleStatusFilter(status: Status) {

        // Clicking the active status removes that filter.
        setFilter(
            filter === status ? 'All' : status
        );
    }


    // ========================================================
    // COMPONENT RENDERING
    // ========================================================

    return (
        <>
            {/* PAGE HEADER */}
            <header>
                <div>
                    <span className="eyebrow">
                        OPERATIONS / IT SUPPORT
                    </span>

                    <h1>Service Desk — Development</h1>

                    <p>
                        Manage requests, priorities and ticket activity.
                    </p>
                </div>

                {/* USER PREFERENCES */}
                <div className="prefs">
                    <label>
                        Current agent

                        <input
                            value={preferences.agent}
                            maxLength={100}
                            onChange={event =>
                                prefDispatch({
                                    type: 'agent',
                                    value: event.target.value
                                })
                            }
                        />
                    </label>

                    <label className="check">
                        <input
                            type="checkbox"
                            checked={preferences.compact}
                            onChange={() =>
                                prefDispatch({
                                    type: 'toggleCompact'
                                })
                            }
                        />

                        Compact view
                    </label>
                </div>
            </header>


            <main>

                {/* DASHBOARD STATISTICS */}
                <div className="stats">
                    {totals.map(total => (
                        <button
                            className={
                                'stat ' +
                                (filter === total.status
                                    ? 'active'
                                    : '')
                            }
                            key={total.status}
                            onClick={() =>
                                handleStatusFilter(total.status)
                            }
                        >
                            <span>
                                {total.status === 'InProgress'
                                    ? 'In progress'
                                    : total.status}
                            </span>

                            <strong>{total.count}</strong>
                        </button>
                    ))}
                </div>


                {/* API ERROR MESSAGE */}
                {error && (
                    <div
                        role="alert"
                        className="error"
                    >
                        {error}

                        <button
                            className="secondary"
                            onClick={() => dispatch(clearError())}
                        >
                            Dismiss
                        </button>
                    </div>
                )}


                <section className="workspace">

                    {/* TICKET QUEUE */}
                    <div className="queue">

                        {/* QUEUE TOOLBAR */}
                        <div className="toolbar">
                            <h2>Ticket queue</h2>

                            <button
                                disabled={busy || loadingTickets}
                                onClick={handleNewTicket}
                            >
                                + New ticket
                            </button>
                        </div>


                        {/* SEARCH AND FILTER CONTROLS */}
                        <div className="filters">
                            <input
                                aria-label="Search tickets"
                                placeholder="Search title or requester"
                                value={search}
                                onChange={event =>
                                    setSearch(event.target.value)
                                }
                            />

                            <select
                                aria-label="Status filter"
                                value={filter}
                                onChange={event =>
                                    setFilter(
                                        event.target.value as Status | 'All'
                                    )
                                }
                            >
                                <option>All</option>

                                {statuses.map(status => (
                                    <option key={status}>
                                        {status}
                                    </option>
                                ))}
                            </select>

                            <button
                                disabled={busy || loadingTickets}
                                className="secondary"
                                onClick={() => void refreshTickets()}
                            >
                                Refresh
                            </button>
                        </div>


                        {/* LOADING INDICATOR */}
                        {(loadingTickets || busy) && (
                            <p role="status">
                                {loadingTickets
                                    ? slowLoading
                                        ? 'Loading is taking longer than usual. The service may be starting up. Please wait.'
                                        : 'Loading tickets…'
                                    : 'Working…'}
                            </p>
                        )}


                        {/* TICKET TABLE COMPONENT */}
                        <TicketTable
                            tickets={visible}
                            onSelect={handleSelectTicket}
                        />
                    </div>


                    {/* TICKET DETAILS AND FORM PANEL */}
                    <aside>
                        {mode === 'new' ||
                            (mode === 'edit' && ticket) ? (

                            <TicketForm
                                key={mode + '-' + selected}
                                ticket={
                                    mode === 'edit'
                                        ? ticket
                                        : undefined
                                }
                                onSave={save}
                                onCancel={() => setMode('detail')}
                                busy={busy}
                            />

                        ) : ticket ? (

                            <TicketDetail
                                key={ticket.id}
                                ticket={ticket}
                                onEdit={() => setMode('edit')}
                                onClose={() => setSelected(null)}
                            />

                        ) : (

                            <div className="empty">
                                <h2>Ticket details</h2>

                                <p>
                                    Select a request to view its activity,
                                    or create a new ticket.
                                </p>
                            </div>

                        )}
                    </aside>

                </section>
            </main>
        </>
    );
}
