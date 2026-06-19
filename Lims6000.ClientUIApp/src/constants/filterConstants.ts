export const FILTER_CONSTANTS = {
    ALL_CLIENTS: 'all',
    ALL_STATUSES: 'all',
    ALL_ASSAYS: 'all'
} as const;

export const TEST_STATUS_CONSTANTS = {
    NOT_BATCHED: 'Not Batched',
    IN_PREP: 'In Prep',
    AWAITING_ANALYSIS: 'Awaiting Analysis',
    ON_INSTRUMENT: 'On Instrument',
    DATA_REVIEW: 'Data Review',
    COMPLETED: 'Completed'
} as const;

export const ALL_TEST_STATUSES = [
    TEST_STATUS_CONSTANTS.NOT_BATCHED,
    TEST_STATUS_CONSTANTS.IN_PREP,
    TEST_STATUS_CONSTANTS.AWAITING_ANALYSIS,
    TEST_STATUS_CONSTANTS.ON_INSTRUMENT,
    TEST_STATUS_CONSTANTS.DATA_REVIEW,
    TEST_STATUS_CONSTANTS.COMPLETED
] as const;

export type FilterConstantValues = typeof FILTER_CONSTANTS[keyof typeof FILTER_CONSTANTS];
export type TestStatusValues = typeof TEST_STATUS_CONSTANTS[keyof typeof TEST_STATUS_CONSTANTS];