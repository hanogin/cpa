import { FormlyFormOptions, FormlyFieldConfig } from "@ngx-formly/core";

export interface DialogFormModel {
    options?: FormlyFormOptions;
    fields: FormlyFieldConfig[];
    title: string;
    message?: string;
    isEdit: boolean;
    url: string;
    propFiledNameToUpdate?: string
    propFiledValue?: number
    clientId?: number
    isActive?: boolean, // Isacitve, nned it here as we dont want to put it in form, so we sendit as additioanl prop
    openByUserId?: number
    model?: any
    isUpdateInside: boolean
}