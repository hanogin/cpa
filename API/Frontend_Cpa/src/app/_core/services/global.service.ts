import { Injectable } from '@angular/core';
import { ApiService } from './_api.service';
import { BehaviorSubject, Observable, of } from 'rxjs';

import { UtilService } from './_util.service';
import { CodeTablerRes, SysTable } from '../models';
import { LocalStorageService } from './_localStorage.service';

@Injectable({
    providedIn: 'root',
})
export class GlobalService {

    private visitApi = 'global/';


    private sysTableSubject: BehaviorSubject<SysTable>;
    public sysTableData: Observable<SysTable>;

    constructor(
        private http: ApiService,
        private utilService: UtilService,
        private localStorageService: LocalStorageService,
    ) {
        this.sysTableSubject = new BehaviorSubject<SysTable>(JSON.parse(sessionStorage.getItem('sysTable')!));
        this.sysTableData = this.sysTableSubject.asObservable();
    }

    public get sysTable(): SysTable {
        return this.sysTableSubject.value;
    }

    getTTable(table: string): Observable<CodeTablerRes[]> {
        return this.http.get(`${this.visitApi}table/${table}`);
    }

    getAllTTable() {
        this.getLastUpdateTTable()
            .subscribe(lastUpdate => {  
                let dataFromLocal = this.localStorageService.getDataJsonParce('sysTable')

                if (!this.sysTable || new Date(dataFromLocal?.lastUpdate) < new Date(lastUpdate)) {
                    this.http.get(`${this.visitApi}table`)
                        .subscribe(item => {
                            this.sysTableSubject.next(item);
                            this.localStorageService.saveDataWithJsonStringry('sysTable', {
                                lastUpdate: lastUpdate,
                                sysTable: item
                            })
                        });
                } else {
                    this.sysTableSubject.next(dataFromLocal.sysTable);
                }
            })
    }

    getDaysOfMOnth(): Observable<any[]> {
        let days = Array.from({ length: 31 }, (_, i) => i + 1)
        return of(
            days.map(x => {
                return { value: x, label: x };
            })
        )
    }


    private getLastUpdateTTable(): Observable<string> {
        return this.http.get(`${this.visitApi}table/lastUpdate`)
    }
}