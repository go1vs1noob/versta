import { PAGE_SIZE_OPTIONS } from '../../lib/constants';

export const OrderListPagination = ({ page, pageSize, total, itemsCount, onPageChange, onPageSizeChange }) => {
    const totalPages = Math.max(1, Math.ceil(total / pageSize));
    const safePage = Math.min(page, totalPages);
    const isFirst = safePage <= 1;
    const isLast = safePage >= totalPages;

    const from = total === 0 ? 0 : (safePage - 1) * pageSize + 1;
    const to = total === 0 ? 0 : from + itemsCount - 1;

    const navButtonClass =
        'inline-flex h-8 w-8 items-center justify-center rounded-md border border-slate-300 bg-white text-slate-700 hover:bg-slate-100 disabled:opacity-40 disabled:pointer-events-none';

    return (
        <div className="flex items-center justify-between gap-4 border-t border-slate-200 bg-white px-4 py-3 text-sm text-slate-600">
            <div>
                Показано {from}–{to} из {total}
            </div>
            <div className="flex items-center gap-3">
                <label className="flex items-center gap-2">
                    <span className="text-slate-500">На странице:</span>
                    <select
                        value={pageSize}
                        onChange={(e) => onPageSizeChange(Number(e.target.value))}
                        className="rounded-md border border-slate-300 bg-white px-2 py-1 text-sm focus:outline-none focus:ring-2 focus:ring-slate-300"
                    >
                        {PAGE_SIZE_OPTIONS.map((option) => (
                            <option key={option} value={option}>
                                {option}
                            </option>
                        ))}
                    </select>
                </label>
                <div className="flex items-center gap-1">
                    <button
                        type="button"
                        onClick={() => onPageChange(1)}
                        disabled={isFirst}
                        className={navButtonClass}
                        aria-label="К первой странице"
                    >
                        «
                    </button>
                    <button
                        type="button"
                        onClick={() => onPageChange(safePage - 1)}
                        disabled={isFirst}
                        className={navButtonClass}
                        aria-label="Предыдущая страница"
                    >
                        ‹
                    </button>
                    <span className="px-2 tabular-nums">
                        {safePage}/{totalPages}
                    </span>
                    <button
                        type="button"
                        onClick={() => onPageChange(safePage + 1)}
                        disabled={isLast}
                        className={navButtonClass}
                        aria-label="Следующая страница"
                    >
                        ›
                    </button>
                    <button
                        type="button"
                        onClick={() => onPageChange(totalPages)}
                        disabled={isLast}
                        className={navButtonClass}
                        aria-label="К последней странице"
                    >
                        »
                    </button>
                </div>
            </div>
        </div>
    );
};
