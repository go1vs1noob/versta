import { useRef } from 'react';
import { Input } from './Input';
import { isAllowedWeightInput } from '../lib/validation';

export const WeightInput = ({ value, onChange, onBlur, error = false, placeholder, className }) => {
    const inputRef = useRef(null);

    return (
        <Input
            ref={inputRef}
            type="text"
            inputMode="decimal"
            placeholder={placeholder}
            error={error}
            value={value ?? ''}
            onBlur={onBlur}
            className={className}
            onChange={(event) => {
                const next = event.target.value;
                if (isAllowedWeightInput(next)) {
                    onChange(next);
                    return;
                }
                if (inputRef.current) {
                    inputRef.current.value = value ?? '';
                }
            }}
        />
    );
};
