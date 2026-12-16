import { Component } from '@angular/core';

@Component({
  selector: 'app-example-1',
  standalone: false,
  templateUrl: './example-1.component.html',
  styleUrl: './example-1.component.scss',
})
export class Example1Component {
  interval = 1000;
  counter = 0;
  running = false;

  tick = () => {
    if (!this.running) return;
    this.counter++;
    // svaki put nanovo uzima interval iz slidera
    console.log(`Novi setTimeout za interval = ${this.interval}.`);
    setTimeout(() => this.tick(), this.interval); //<--- dorađeno nakon nastave - da bude u skladu sa example1.component
  };

  startTimer = () => {
    if (this.running) return;
    this.running = true;
    this.tick();
  };

  stopTimer = () => {
    this.running = false;
  };
}
