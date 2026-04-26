import { NgModule } from '@angular/core';

import { MaterialModule } from './modules/material.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MtxModule } from './modules/mtx.module copy';
import { CommonModule } from '@angular/common';
import { LayoutComponent } from './layout/layout/layout.component';
import { RouterModule } from '@angular/router';


const COMP = [
]

const MODULE = [
  CommonModule,
  RouterModule,

  ReactiveFormsModule,
  FormsModule,

  MaterialModule,
  MtxModule,
]

@NgModule({
  declarations: [
    ...COMP,

    LayoutComponent,
  ],
  imports: [
    ...MODULE
  ],
  exports: [
    ...MODULE,
    ...COMP
  ]
})
export class SharedModule { }
