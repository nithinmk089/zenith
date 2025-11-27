import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { BoardService } from '../board.service';
import { CdkDragDrop, moveItemInArray, transferArrayItem } from '@angular/cdk/drag-drop';
import { WorkItemService } from '../work-item.service';
import { FormControl, Validators } from '@angular/forms';

@Component({
  selector: 'app-board',
  standalone: false,
  templateUrl: './board.component.html',
  styleUrl: './board.component.scss'
})

export class BoardComponent implements OnInit {
  board: any;
  isLoading = true;
  projectPublicId: string | null = null;

  newCardForm = new FormControl('', [Validators.required]);
  showNewCardFormForState: string | null = null;
  isDetailModalOpen = false;
  selectedWorkItem: any = null;

  constructor(
    private route: ActivatedRoute,
    private boardService: BoardService,
    private workItemService: WorkItemService
  ) { }

  ngOnInit(): void {
    this.projectPublicId = this.route.parent?.snapshot.paramMap.get('id') || null;
    
    if (this.projectPublicId) {
      this.boardService.getBoard(this.projectPublicId).subscribe(data => {
        this.board = data;
        this.isLoading = false;
      });
    }
  }

  onDrop(event: CdkDragDrop<any[]>): void {
    if (event.previousContainer === event.container) {
      moveItemInArray(event.container.data, event.previousIndex, event.currentIndex);
    } else {
      transferArrayItem(
        event.previousContainer.data,
        event.container.data,
        event.previousIndex,
        event.currentIndex
      );
      
      const workItem = event.container.data[event.currentIndex];
      const newStateId = event.container.id;

      this.workItemService.updateState(workItem.publicId, newStateId).subscribe({
        next: () => console.log('Work item state updated successfully.'),
        error: (err) => {
          console.error('Failed to update work item state', err);
          transferArrayItem(
            event.container.data,
            event.previousContainer.data,
            event.currentIndex,
            event.previousIndex
          );
        }
      });
    }
  }

  onAddCardSubmit(): void {
    if (this.newCardForm.invalid || !this.projectPublicId) {
      return;
    }
    const title = this.newCardForm.value!;
    this.workItemService.create(this.projectPublicId, title).subscribe(newWorkItem => {
      const targetState = this.board.states.find((s: any) => s.publicId === newWorkItem.statePublicId);
      if (targetState) {
        targetState.workItems.push(newWorkItem);
      }
      this.closeNewCardForm();
    });
  }
  openNewCardForm(stateId: string): void {
    this.showNewCardFormForState = stateId;
  }

  closeNewCardForm(): void {
    this.showNewCardFormForState = null;
    this.newCardForm.reset();
  }
  openWorkItemDetail(item: any): void {
    this.selectedWorkItem = item;
    this.isDetailModalOpen = true;
  }

  closeWorkItemDetail(): void {
    this.isDetailModalOpen = false;
    this.selectedWorkItem = null;
  }
}
