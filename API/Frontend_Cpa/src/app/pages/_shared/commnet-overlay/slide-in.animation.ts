// slide-in-out.animation.ts
import { animate, style, transition, trigger } from '@angular/animations';

export const slideInOutAnimation = trigger('slideInOut', [
  transition(':enter', [
    style({ transform: 'translateX(-100%)' }),
    animate('300ms ease', style({ transform: 'translateX(0)' })),
  ]),
  transition(':leave', [
    animate('300ms ease', style({ transform: 'translateX(100%)' })),
  ]),
]);
