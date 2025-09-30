def require_arg_types(*types_):
    def decorator(func):
        def wrapper(*args):
            if len(args) != len(types_):
                raise TypeError("Неверное количество аргументов")
            if not all(isinstance(a, t) for a, t in zip(args, types_)):
                raise TypeError("Несовпадение типов аргументов")
            return func(*args)
        return wrapper
    return decorator


@require_arg_types(int, str, float)
def pack(a, b, c):
    return a, b, c


print(pack(1, "x", 2.5))   # (1, 'x', 2.5)
print(pack("1", "x", 2.5)) # TypeError
