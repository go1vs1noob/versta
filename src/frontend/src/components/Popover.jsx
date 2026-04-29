import { useEffect, useLayoutEffect, useRef, useState } from 'react';
import { createPortal } from 'react-dom';

const TRIGGER_ATTR = 'data-popover-trigger';
const CONTENT_ATTR = 'data-popover-content';

export const Popover = ({ triggerClassName = '', renderTrigger, children }) => {
    const [open, setOpen] = useState(false);
    const [position, setPosition] = useState({ top: 0, left: 0 });
    const triggerRef = useRef(null);

    useLayoutEffect(() => {
        if (!open || !triggerRef.current) {
            return;
        }
        const rect = triggerRef.current.getBoundingClientRect();
        setPosition({
            top: rect.bottom + window.scrollY + 4,
            left: rect.left + window.scrollX
        });
    }, [open]);

    useEffect(() => {
        if (!open) {
            return undefined;
        }
        const handleMouseDown = (event) => {
            const target = event.target;
            if (target?.closest?.(`[${TRIGGER_ATTR}]`) || target?.closest?.(`[${CONTENT_ATTR}]`)) {
                return;
            }
            setOpen(false);
        };
        document.addEventListener('mousedown', handleMouseDown);
        return () => document.removeEventListener('mousedown', handleMouseDown);
    }, [open]);

    const close = () => setOpen(false);
    const toggle = () => setOpen((value) => !value);

    return (
        <>
            <div
                ref={triggerRef}
                {...{ [TRIGGER_ATTR]: '' }}
                role="button"
                tabIndex={0}
                onClick={toggle}
                onKeyDown={(event) => {
                    if (event.key === 'Enter' || event.key === ' ') {
                        event.preventDefault();
                        toggle();
                    }
                }}
                className={triggerClassName}
            >
                {renderTrigger({ open, close })}
            </div>
            {open
                ? createPortal(
                      <div
                          {...{ [CONTENT_ATTR]: '' }}
                          style={{ position: 'absolute', top: position.top, left: position.left, zIndex: 50 }}
                          className="rounded-md border border-slate-200 bg-white p-3 shadow-lg"
                      >
                          {children({ close })}
                      </div>,
                      document.body
                  )
                : null}
        </>
    );
};
