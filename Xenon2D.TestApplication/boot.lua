function start()
	local stm32ioc = nil
	push(0, eax)
	push(31, ebx)
	add(eax, ebx)
	pop(ebx)
	poll(eax, r3)
	interrupt(41)
	stm32ioc = gtc(r3)
end