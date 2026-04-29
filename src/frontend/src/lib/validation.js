export const WEIGHT_INPUT_PATTERN = /^\d{0,6}([.,]\d{0,2})?$/;
export const WEIGHT_FINAL_PATTERN = /^\d{1,6}([.,]\d{1,2})?$/;

export const isAllowedWeightInput = (value) => value === '' || WEIGHT_INPUT_PATTERN.test(value);
