import { MatPaginatorIntl } from '@angular/material/paginator';

export class CustomMatPaginatorIntl extends MatPaginatorIntl {
    override itemsPerPageLabel = '';
    override nextPageLabel = 'עמוד הבא';
    override previousPageLabel = 'עמוד קודם';

    override getRangeLabel = (page: number, pageSize: number, length: number) => {
        if (length === 0 || pageSize === 0) {
            return `0 מתוך ${length}`;
        }
        const start = page * pageSize + 1;
        const end = Math.min((page + 1) * pageSize, length);
        return `${start}-${end} מתוך ${length}`;
    };
}
