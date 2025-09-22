class CPU:
    def __init__(self, frequency: float, cores: int):
        self.frequency = frequency
        self.cores = cores 

    def __str__(self):
        return f"ЦП: {self.cores} Ядра, {self.frequency} ГГц"

class Memory:
    def __init__(self, capacity: int, memory_type: str):
        self.capacity = capacity 
        self.memory_type = memory_type 

    def __str__(self):
        return f"Память: {self.capacity} ГБ {self.memory_type}"

class Computer:
    def __init__(self, serial_number: str, os: str, motherboard: str, cpu: CPU, memory_modules: list):
        self.serial_number = serial_number
        self.os = os
        self.motherboard = motherboard
        self.cpu = cpu
        self.memory_modules = memory_modules

    def __str__(self):
        memory_info = "\n  ".join(str(mem) for mem in self.memory_modules)
        return (f"Серийник: {self.serial_number}\n"
                f"Операционка: {self.os}\n"
                f"Материнка: {self.motherboard}\n"
                f"{self.cpu}\n"
                f"модули памяти:\n  {memory_info}")


if __name__ == "__main__":
    cpu1 = CPU(3.6, 8)
    mem1 = Memory(16, "DDR4")
    mem2 = Memory(16, "DDR4")

    pc = Computer("SN123456", "Windows 7", "ASUS ROG STRIX B550-F", cpu1, [mem1, mem2])
    print(pc)
