import React from 'react';
import { Listbox, ListboxItem } from '@heroui/react';
import { NCModal, ModalContent, ModalHeader, ModalBody, NCInput } from '../base';
import { Search, ArrowRight } from 'lucide-react';
import { useSearchModal } from './useSearchModal';

interface SearchModalProps {
  isOpen: boolean;
  onOpenChange: (isOpen: boolean) => void;
}

const SearchModal: React.FC<SearchModalProps> = ({ isOpen, onOpenChange }) => {
  const { searchQuery, setSearchQuery, filteredItems, handleNavigate } = useSearchModal(isOpen, onOpenChange);

  return (
    <NCModal
      isOpen={isOpen}
      onOpenChange={onOpenChange}
      size="2xl"
      placement="top"
      hideCloseButton
      isDismissable={true}
      isKeyboardDismissDisabled={false}
      classNames={{
        wrapper: "overflow-hidden",
        backdrop: "overflow-hidden"
      }}
    >
      <ModalContent className="p-0 overflow-visible">
        <ModalHeader className="px-0 py-3">
          <NCInput
            autoFocus
            placeholder="Search for pages..."
            size="lg"
            variant="underlined"
            startContent={
              <div className="pl-4">
                <Search className="w-5 h-5 text-default-400" />
              </div>
            }
            endContent={
              <div className="flex items-center gap-1 pr-4">
                <kbd className="px-1.5 py-0.5 text-xs font-semibold text-default-500 bg-default-100 rounded">ESC</kbd>
              </div>
            }
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
            fullWidth
          />
        </ModalHeader>
        <ModalBody className="px-2 pb-2 pt-0 max-h-[400px] overflow-y-auto overflow-x-hidden">
          {filteredItems.length > 0 ? (
            <Listbox
              aria-label="Navigation items"
              onAction={(key) => {
                const item = filteredItems.find(i => i.id === key);
                if (item) handleNavigate(item.path);
              }}
            >
              {filteredItems.map((item) => (
              <ListboxItem
                key={item.id}
                startContent={
                  <div className="flex items-center justify-center w-10 h-10 rounded-lg bg-default-100">
                    {item.icon}
                  </div>
                }
                endContent={<ArrowRight className="w-4 h-4 text-default-400" />}
                className="py-3 px-2 data-[hover=true]:bg-default-100"
              >
                <div className="flex flex-col">
                  <span className="text-foreground font-medium">{item.title}</span>
                  <span className="text-xs text-default-500">{item.description}</span>
                </div>
              </ListboxItem>
            ))}
            </Listbox>
          ) : (
            <div className="flex flex-col items-center justify-center py-8 text-center">
              <Search className="w-12 h-12 text-default-300 mb-3" />
              <p className="text-default-500 text-sm">No results found</p>
              <p className="text-default-400 text-xs mt-1">Try searching with different keywords</p>
            </div>
          )}
        </ModalBody>
      </ModalContent>
    </NCModal>
  );
};

export default SearchModal;