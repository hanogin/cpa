export interface FormModel {
    filedName: string,
    type?: FromType;
    label?: string;
    fromClass?: string;
    id?: string;
    value?: any;
    rules?: Ruls;
    selectOpt?: {
        api: string,
        propertyToSelect: string,
        placeholder: string,
        bindLabel: string,
        bindValue: string,
        isClear?: boolean
    }
    dateOpt?: {
        isHebDate: boolean
    }
}

interface Ruls {
    required: boolean
}

export enum FromType {
    Text,
    Number,
    Checkbox,
    Select,
    Date,
}