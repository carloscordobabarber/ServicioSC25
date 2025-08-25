import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ContenedorCardsComponent } from './contenedor-cards.component';

describe('ContenedorCardsComponent', () => {
  let component: ContenedorCardsComponent;
  let fixture: ComponentFixture<ContenedorCardsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ContenedorCardsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ContenedorCardsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
