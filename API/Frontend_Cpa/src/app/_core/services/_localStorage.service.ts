import { Injectable } from '@angular/core';

@Injectable({
    providedIn: 'root'
})
export class LocalStorageService {

    constructor() { }

    public saveData(key: string, value: any) {
        localStorage.setItem(key, value);
    }

    public saveDataWithJsonStringry(key: string, value: any) {
        let obj = JSON.stringify(value);
        localStorage.setItem(key, obj);
    }

    public getData(key: string) {
        return localStorage.getItem(key)
    }

    public getDataJsonParce(key: string) {
        return JSON.parse(localStorage.getItem(key))
    }
    public removeData(key: string) {
        localStorage.removeItem(key);
    }

    public clearData() {
        localStorage.clear();
    }
}