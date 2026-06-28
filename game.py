import pygame

# تنظیمات اولیه
pygame.init()
screen = pygame.display.set_mode((800, 600))
pygame.display.set_caption("بازی آموزشی رنگ‌ها")

# رنگ‌ها
WHITE = (255, 255, 255)
BLUE = (0, 0, 255)
RED = (255, 0, 0)

# حلقه اصلی بازی
running = True
while running:
    for event in pygame.event.get():
        if event.type == pygame.QUIT:
            running = False

    screen.fill(WHITE)
    
    # رسم یک سبد (مربع)
    pygame.draw.rect(screen, BLUE, [100, 400, 150, 150])
    
    # رسم یک شیء قابل حرکت (دایره)
    pygame.draw.circle(screen, RED, (400, 200), 50)
    
    pygame.display.flip()

pygame.quit()