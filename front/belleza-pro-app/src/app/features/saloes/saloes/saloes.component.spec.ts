/* tslint:disable:no-unused-variable */
import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { DebugElement } from '@angular/core';

import { SaloesComponent } from './saloes.component';

describe('SaloesComponent', () => {
  let component: SaloesComponent;
  let fixture: ComponentFixture<SaloesComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SaloesComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SaloesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
