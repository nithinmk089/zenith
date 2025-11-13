import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { BoardService } from '../board.service';
import { CdkDragDrop, moveItemInArray, transferArrayItem } from '@angular/cdk/drag-drop';
import { WorkItemService } from '../work-item.service';

@Component({
  selector: 'app-board',
  standalone: false,
  templateUrl: './board.component.html',
  styleUrl: './board.component.scss'
})

export class BoardComponent implements OnInit {
  board: any;
  isLoading = true;

  constructor(
    private route: ActivatedRoute,
    private boardService: BoardService,
    private workItemService: WorkItemService
  ) { }

  ngOnInit(): void {
    const projectPublicId = this.route.parent?.snapshot.paramMap.get('id');
    
    if (projectPublicId) {
      this.boardService.getBoard(projectPublicId).subscribe(data => {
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

      console.log(`Item ${workItem.publicId} moved to state ${newStateId}`);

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
}
